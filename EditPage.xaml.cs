using _177918.Models;
using System.Diagnostics;
using System.Globalization;

namespace _177918;

[QueryProperty(nameof(Training), "Training")]
public partial class EditPage : ContentPage
{
    private Training? _training;
    private Training? _original;
    private bool _saved = false;

    public Training Training
    {
        set
        {
            _original = value;
            _training = _original.Clone();

            foreach (var exercise in value.Exercises)
            {
                _training.Exercises.Add(exercise.Clone());
            }

            BindingContext = _training;
        }
    }

    public EditPage()
    {
        InitializeComponent();
    }

    private async void SaveChanges_Clicked(object sender, EventArgs e)
    {
        if (_training == null || _saved) return;

        TrainingStore.Update(_training);

        _original!.TrainingName = _training.TrainingName;
        _original.Duration = _training.Duration;
        _original.Date = _training.Date;

        _original.Exercises.Clear();
        foreach (var exercise in _training.Exercises)
        {
            _original.Exercises.Add(exercise);
        }

        var index = TrainingStore.All.IndexOf(_training);
        if (index >= 0)
            TrainingStore.All[index] = _training;

        _saved = true;
        await Shell.Current.GoToAsync("..");
    }

    private async void OnBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void ClearErrors(object sender, TextChangedEventArgs e)
    {
    }

    private void DeleteExercise_Clicked(object sender, EventArgs e)
    {
        if (_training == null || _original == null || _saved) return;
        if (sender is not ImageButton button || button.BindingContext is not Exercise exercise) return;

        _training.Exercises.Remove(exercise);
        TrainingStore.DeleteExercise(exercise);
    }

    private async void DeleteTraining_Clicked(object sender, EventArgs e)
    {
        if (_training == null || _original == null || _saved) return;

        TrainingStore.Delete(_original);
        await Shell.Current.GoToAsync("../..");
    }
}