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
        _ = CheckCameraPermissions();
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

    private async Task CheckCameraPermissions()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.Camera>();

        if (!MediaPicker.Default.IsCaptureSupported && status == PermissionStatus.Denied)
        {
            TakePhotoButton.IsVisible = false;
            TakePhotoButton.IsEnabled = false;
        }
        else
        {
            TakePhotoButton.IsVisible = true;
            TakePhotoButton.IsEnabled = true;
        }
    }

    private async void OnProfileClicked(object? sender, EventArgs args)
    {
        await Shell.Current.GoToAsync("..");
    }
    private async void OnTakePhotoClicked(object? sender, EventArgs args)
    {
        await SavePhotoAsync(await MediaPicker.Default.CapturePhotoAsync());
    }

    private async void OnGetPhotoClicked(object? sender, EventArgs args)
    {
        await SavePhotoAsync(await MediaPicker.Default.PickPhotoAsync());
    }

    private async Task SavePhotoAsync(FileResult? photo)
    {
        if (photo is null) return;

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";
        var target = Path.Combine(FileSystem.AppDataDirectory, fileName);

        using (var src = await photo.OpenReadAsync())
        using (var dst = File.Create(target))
        {
            await src.CopyToAsync(dst);
        }

        _training.ImagePath = fileName;
        PhotoImage.Source = ImageSource.FromFile(target);
    }

    private void OnExerciseDivClicked(object? sender, EventArgs args)
    {
        ExercisesList.IsVisible = true;
        AddExerciseCard.IsVisible = true;
        PhotoDiv.IsVisible = false;
    }

    private void OnPhotoDivClicked(object? sender, EventArgs args)
    {
        ExercisesList.IsVisible = false;
        AddExerciseCard.IsVisible = false;
        PhotoDiv.IsVisible = true;
    }

    private async void OnAddExerciseClicked(object? sender, EventArgs args)
    {
        var name = NameEntry.Text?.Trim() ?? string.Empty;
        var seriesReady = int.TryParse(SerieEntry.Text, out var series) && series > 0;
        var repsReady = int.TryParse(RepsEntry.Text, out var reps) && reps > 0;
        var weightReady = int.TryParse(WeightEntry.Text, out var weight) && weight  > -1;


        if (name.Length is 0 || name.Length > 40)
        {
            NameFrame.Stroke = Application.Current?.Resources["Danger"] as Color ?? Colors.Red;
            NameError.Text = "Podaj nazwę ćwiczenia (1-40 znaków)";
            NameError.IsVisible = true;
        }

        if (!seriesReady)
        {
            SerieFrame.Stroke = Application.Current?.Resources["Danger"] as Color ?? Colors.Red;
            SerieError.Text = "Podaj liczbę serii";
            SerieError.IsVisible = true;
        }

        if (!repsReady)
        {
            RepsFrame.Stroke = Application.Current?.Resources["Danger"] as Color ?? Colors.Red;
            RepsError.Text = "Podaj liczbę powtórzeń";
            RepsError.IsVisible = true;
        }

        if (!weightReady)
        {
            WeightFrame.Stroke = Application.Current?.Resources["Danger"] as Color ?? Colors.Red;
            WeightError.Text = "Podaj ciężar";
            WeightError.IsVisible = true;
        }

        if (name.Length is 0 || !seriesReady || !repsReady || !weightReady) return;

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
        NameError.IsVisible = false;
        SerieError.IsVisible = false;
        RepsError.IsVisible = false;
        WeightError.IsVisible = false;
        NameFrame.Stroke = Colors.Transparent;
        SerieFrame.Stroke = Colors.Transparent;
        RepsFrame.Stroke = Colors.Transparent;
        WeightFrame.Stroke = Colors.Transparent;
    }

    private void ClearRowErrors(object? sender, TextChangedEventArgs args)
    {
        if (sender is not Entry entry || entry.Parent is not Border frame) return;
        if (frame.Parent is not VerticalStackLayout cell) return;

        var label = cell.Children.OfType<Label>().FirstOrDefault();
        if (label is not null) label.IsVisible = false;
        frame.Stroke = Colors.Transparent;
    }

    private void DeleteExercise_Clicked(object sender, EventArgs e)
    {
        if (_training == null || _saved) return;
        if (sender is not ImageButton button || button.BindingContext is not Exercise exercise) return;

        _training.Exercises.Remove(exercise);
    }

    private void UpdateExercise_Clicked(object sender, EventArgs e)
    {
        if (_training == null || _saved) return;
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

        var index = _training.Exercises.IndexOf(exercise);
        if (index >= 0) _training.Exercises[index] = exercise;
    }
}