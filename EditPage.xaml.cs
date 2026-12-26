using _177918.Models;
using _177918.ViewModles;
using System.Diagnostics;
using System.Globalization;

namespace _177918;

[QueryProperty(nameof(Training), "Training")]
public partial class EditPage : ContentPage
{
    private readonly EditPageViewModel _vm = new();
    private Training? _training;
    private Training? _original;

    public Training Training
    {
        set
        {
            _vm.Load(value);
        }
    }

    public EditPage()
    {
        InitializeComponent();
        BindingContext = _vm;
        _ = _vm.CheckCameraPermissions();
    }

    private void ClearErrors(object? sender, TextChangedEventArgs args) => _vm.ClearErrors();
    private void DeleteExercise_Clicked(object sender, EventArgs e)
    {
        if (sender is not ImageButton button || button.BindingContext is not Exercise exercise) return;
        _vm.DeleteExercise(exercise);
    }


    private void UpdateExercise_Clicked(object sender, EventArgs e)
    {
        if (_vm.Saved) return;
        if (sender is not ImageButton button || button.BindingContext is not Exercise exercise) return;
        if (button.Parent is not Grid row) return;
        if (row.Parent is not Border card) return;

        var nameError = card.FindByName<Label>("NameExerciseError");
        var seriesError = card.FindByName<Label>("SeriesExerciseError");
        var repsError = card.FindByName<Label>("RepsExerciseError");
        var weightError = card.FindByName<Label>("WeightExerciseError");
        var nameFrame = card.FindByName<Border>("NameExerciseFrame");
        var seriesFrame = card.FindByName<Border>("SeriesExerciseFrame");
        var repsFrame = card.FindByName<Border>("RepsExerciseFrame");
        var weightFrame = card.FindByName<Border>("WeightExerciseFrame");

        var name = card.FindByName<Entry>("NameExerciseEntry")?.Text?.Trim() ?? string.Empty;
        var seriesReady = int.TryParse(card.FindByName<Entry>("SeriesExerciseEntry")?.Text?.Trim(), out int parsedSeries) && parsedSeries > 0;
        var repsReady = int.TryParse(card.FindByName<Entry>("RepsExerciseEntry")?.Text?.Trim(), out int parsedReps) && parsedReps > 0;
        var weightReady = int.TryParse(card.FindByName<Entry>("WeightExerciseEntry")?.Text?.Trim(), out int parsedWeight) && parsedWeight > -1;

        nameError.IsVisible = false; nameFrame.Stroke = Colors.Transparent;
        seriesError.IsVisible = false; seriesFrame.Stroke = Colors.Transparent;
        repsError.IsVisible = false; repsFrame.Stroke = Colors.Transparent;
        weightError.IsVisible = false; weightFrame.Stroke = Colors.Transparent;


        if (name.Length is 0 || name.Length > 40)
        {
            nameFrame.Stroke = Application.Current?.Resources["Danger"] as Color ?? Colors.Red;
            nameError.Text = "Podaj nazwę ćwiczenia (1-40 znaków)";
            nameError.IsVisible = true;
        }

        if (!seriesReady)
        {
            seriesFrame.Stroke = Application.Current?.Resources["Danger"] as Color ?? Colors.Red;
            seriesError.Text = "Podaj liczbę serii";
            seriesError.IsVisible = true;
        }

        if (!repsReady)
        {
            repsFrame.Stroke = Application.Current?.Resources["Danger"] as Color ?? Colors.Red;
            repsError.Text = "Podaj liczbę powtórzeń";
            repsError.IsVisible = true;
        }

        if (!weightReady)
        {
            weightFrame.Stroke = Application.Current?.Resources["Danger"] as Color ?? Colors.Red;
            weightError.Text = "Podaj ciężar";
            weightError.IsVisible = true;
        }

        if (name.Length is 0 || !seriesReady || !repsReady || !weightReady)
        {
            return;
        }
        exercise.ExerciseName = name;
        exercise.Series = parsedSeries;
        exercise.Reps = parsedReps;
        exercise.Weight = parsedWeight;

        var index = _vm.Training.Exercises.IndexOf(exercise);
        if (index >= 0) _vm.Training.Exercises[index] = exercise;
    }
}