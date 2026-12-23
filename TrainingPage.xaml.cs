using _177918.Models;
using _177918.ViewModles;
using System.Diagnostics;
using System.Globalization;

namespace _177918;

public partial class TrainingPage : ContentPage
{
    private readonly TrainingPageViewModel _vm = new();
    private IDispatcherTimer? _timer;

    public TrainingPage()
	{
		InitializeComponent();
        BindingContext = _vm;
        _ = _vm.CheckCameraPermissions();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _vm.Stopwatch.Start();
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);

        _timer.Tick += (_, _) => TimerLabel.Text = _vm.Stopwatch.Elapsed.ToString(@"mm\:ss");
        _timer.Start();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _timer?.Stop();
        _timer = null;
        _vm.Stopwatch.Stop();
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

        var r = _vm.TryUpdateExercise(exercise,
            card.FindByName<Entry>("NameExerciseEntry")?.Text?.Trim() ?? string.Empty,
            card.FindByName<Entry>("SeriesExerciseEntry")?.Text?.Trim() ?? string.Empty,
            card.FindByName<Entry>("RepsExerciseEntry")?.Text?.Trim() ?? string.Empty,
            card.FindByName<Entry>("WeightExerciseEntry")?.Text?.Trim() ?? string.Empty);

        var nameError = card.FindByName<Label>("NameExerciseError");
        var seriesError = card.FindByName<Label>("SeriesExerciseError");
        var repsError = card.FindByName<Label>("RepsExerciseError");
        var weightError = card.FindByName<Label>("WeightExerciseError");
        var nameFrame = card.FindByName<Border>("NameExerciseFrame");
        var seriesFrame = card.FindByName<Border>("SeriesExerciseFrame");
        var repsFrame = card.FindByName<Border>("RepsExerciseFrame");
        var weightFrame = card.FindByName<Border>("WeightExerciseFrame");
     
        nameError.IsVisible = false; nameFrame.Stroke = Colors.Transparent;
        seriesError.IsVisible = false; seriesFrame.Stroke = Colors.Transparent;
        repsError.IsVisible = false; repsFrame.Stroke = Colors.Transparent;
        weightError.IsVisible = false; weightFrame.Stroke = Colors.Transparent;


        if (!r.NameOk)
        {
            nameFrame.Stroke = Application.Current?.Resources["Danger"] as Color ?? Colors.Red;
            nameError.Text = "Podaj nazwę ćwiczenia (1-40 znaków)";
            nameError.IsVisible = true;
        }

        if (!r.SeriesOk)
        {
            seriesFrame.Stroke = Application.Current?.Resources["Danger"] as Color ?? Colors.Red;
            seriesError.Text = "Podaj liczbę serii";
            seriesError.IsVisible = true;
        }

        if (!r.RepsOk)
        {
            repsFrame.Stroke = Application.Current?.Resources["Danger"] as Color ?? Colors.Red;
            repsError.Text = "Podaj liczbę powtórzeń";
            repsError.IsVisible = true;
        }

        if (!r.WeightOk)
        {
            weightFrame.Stroke = Application.Current?.Resources["Danger"] as Color ?? Colors.Red;
            weightError.Text = "Podaj ciężar";
            weightError.IsVisible = true;
        }

        if (!r.NameOk || !r.SeriesOk || !r.RepsOk || !r.WeightOk)
        {
            return;
        }

        var index = _vm.Training.Exercises.IndexOf(exercise);
        if (index >= 0) _vm.Training.Exercises[index] = exercise;
    }
}