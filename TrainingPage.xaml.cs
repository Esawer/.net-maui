using _177918.Models;
using System.Diagnostics;
using System.Globalization;

namespace _177918;

public partial class TrainingPage : ContentPage
{
    private bool _saved;
    private readonly Training _training = new() { Date = DateTime.Now };

    private readonly Stopwatch _stopwatch = new();

    private IDispatcherTimer? _timer;

    public TrainingPage()
	{
		InitializeComponent();
        BindingContext = _training;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _stopwatch.Start();
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);

        _timer.Tick += (_, _) => TimerLabel.Text = _stopwatch.Elapsed.ToString(@"mm\:ss");
        _timer.Start();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _timer?.Stop();
        _timer = null;
        _stopwatch.Stop();
    }

    private async void OnProfileClicked(object? sender, EventArgs args)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnSaveClicked(object? sender, EventArgs args)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnAddExerciseClicked(object? sender, EventArgs args)
    {
        var name = NameEntry.Text?.Trim() ?? string.Empty;
        var seriesReady = int.TryParse(SerieEntry.Text, out var series) && series > 0;
        var repsReady = int.TryParse(RepsEntry.Text, out var reps) && reps > 0;
        var weightReady = int.TryParse(WeightEntry.Text, out var weight) && weight  > -1;


        SetError(NameFrame, NameError, name.Length is 0 or > 40 ? "Podaj nazwę ćwiczenia (1-40 znaków)" : null);
        SetError(SerieFrame, SerieError, seriesReady ? null : "Podaj poprawną liczbę serii");
        SetError(RepsFrame, RepsError, repsReady ? null : "Podaj poprawną liczbę powtórzeń");
        SetError(WeightFrame, WeightError, weightReady ? null : "Podaj poprawną wagę");

        if (name.Length is 0 || !seriesReady || !repsReady || !weightReady)
        {
            return;
        }

        _training.Exercises.Add(new Exercise
        {
            ExerciseName = name,
            Series = series,
            Reps = reps,
            Weight = weight
        });

        NameEntry.Text = "";
        SerieEntry.Text = "";
        RepsEntry.Text = "";
        WeightEntry.Text = "";

    }

    private async void OnFinishTrainingClicked(object? sender, EventArgs args)
    {
        if (_saved) return;

        _training.TrainingName = string.IsNullOrWhiteSpace(_training.TrainingName)
        ? $"Trening {_training.Date:d.MM}"
        : _training.TrainingName;

        _training.Duration = _stopwatch.Elapsed;
        TrainingStore.Save(_training);
        TrainingStore.All.Add(_training);
        _saved = true;
        await Shell.Current.GoToAsync("..");
    }

    private void ClearErrors(object? sender, TextChangedEventArgs args)
    {
        SetError(NameFrame, NameError, null);
        SetError(SerieFrame, SerieError, null);
        SetError(RepsFrame, RepsError, null);
        SetError(WeightFrame, WeightError, null);
    }

    private static void SetError(Border frame, Label error, string? message)
    {
        error.Text = message ?? string.Empty;
        error.IsVisible = message is not null;
        frame.Stroke = message is null
            ? Colors.Transparent
            : (Application.Current?.Resources["Danger"] as Color ?? Colors.Red);
        frame.StrokeThickness = message is null ? 1 : 2;
    }
}