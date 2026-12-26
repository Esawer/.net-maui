using _177918.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;

namespace _177918.ViewModles;

public partial class EditPageViewModel : ObservableObject
{
    public bool Saved { get; set; }

    [ObservableProperty] private Training _original = new() { Date = DateTime.Now };
    [ObservableProperty] private Training _training = new() { Date = DateTime.Now };

    [ObservableProperty] private bool _isEditDivVisible = true;
    [ObservableProperty] private bool _isPhotoDivVisible;
    [ObservableProperty] private bool _canTakePhoto;
    [ObservableProperty] private ImageSource _imgSource;
    [ObservableProperty] private string _durationText = "";

    [ObservableProperty] private string _newExerciseName = "";
    [ObservableProperty] private string _newExerciseSeries = "";
    [ObservableProperty] private string _newExerciseReps = "";
    [ObservableProperty] private string _newExerciseWeight = "";
    [ObservableProperty] private Brush? _nameFrame;
    [ObservableProperty] private Brush? _serieFrame;
    [ObservableProperty] private Brush? _repsFrame;
    [ObservableProperty] private Brush? _weightFrame;
    [ObservableProperty] private bool _nameError;
    [ObservableProperty] private bool _serieError;
    [ObservableProperty] private bool _repsError;
    [ObservableProperty] private bool _weightError;
    [ObservableProperty] private string _nameErrorText;
    [ObservableProperty] private string _serieErrorText;
    [ObservableProperty] private string _repsErrorText;
    [ObservableProperty] private string _weightErrorText;

    public void Load(Training original)
    {
        Original = original;
        Training = Original.Clone();

        foreach (var exercise in original.Exercises)
        {
            Training.Exercises.Add(exercise.Clone());
        }

        DurationText = Training.Duration.ToString(@"h\:mm\:ss");


        ImgSource = string.IsNullOrEmpty(Training.ImagePath)
            ? null  
            : ImageSource.FromFile(Path.Combine(FileSystem.AppDataDirectory, Training.ImagePath));

    }

    [RelayCommand]
    private async Task GoBack() => await Shell.Current.GoToAsync("..");

    [RelayCommand]
    private async Task DeleteTraining()
    {
        if (Saved) return;
        Saved = true;

        TrainingStore.Delete(Original);
        await Shell.Current.GoToAsync("../..");
    }

    [RelayCommand]
    private async Task SaveChanges()
    {
        if (Saved) return;
        Saved = true;

        if (TimeSpan.TryParse(DurationText, out var duration))
            Training.Duration = duration;

        var oldName = Original.ImagePath;
        TrainingStore.Update(Training);

        Original.TrainingName = Training.TrainingName;
        Original.Duration = Training.Duration;
        Original.Date = Training.Date;
        Original.ImagePath = Training.ImagePath;

        Original.Exercises.Clear();

        foreach (var exercise in Training.Exercises)
        {
            Original.Exercises.Add(exercise);
        }

        if (oldName != Training.ImagePath && !string.IsNullOrEmpty(oldName))
            File.Delete(Path.Combine(FileSystem.AppDataDirectory, oldName));

        var index = TrainingStore.All.IndexOf(Original);
        if (index >= 0)
            TrainingStore.All[index] = Training;

        await Shell.Current.GoToAsync("..");
    }

    public void DeleteExercise(Exercise exercise)
    {
        if (Training == null || Saved) return;

        Training.Exercises.Remove(exercise);
        TrainingStore.DeleteExercise(exercise);
    }

    [RelayCommand]
    private void DeletePhoto()
    {
        Training.ImagePath = null;
        ImgSource = null;
    }


    public async Task CheckCameraPermissions()
    {
        var status = await Permissions.RequestAsync<Permissions.Camera>();
        CanTakePhoto = MediaPicker.Default.IsCaptureSupported && status != PermissionStatus.Denied;
    }

    [RelayCommand]
    private void ChangeToPhotoDiv()
    {
        IsPhotoDivVisible = true;
        IsEditDivVisible = false;
    }

    [RelayCommand]
    private void ChangeToEditDiv()
    {
        IsPhotoDivVisible = false;
        IsEditDivVisible = true;
    }

    [RelayCommand]
    private async Task TakePhoto()
    {
        await SavePhoto(await MediaPicker.Default.CapturePhotoAsync());
    }

    [RelayCommand]
    private async Task GetPhoto()
    {
        await SavePhoto(await MediaPicker.Default.PickPhotoAsync());
    }

    private async Task SavePhoto(FileResult? photo)
    {
        if (photo is null) return;

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";
        var target = Path.Combine(FileSystem.AppDataDirectory, fileName);

        using (var src = await photo.OpenReadAsync())
        using (var dst = File.Create(target))
        {
            await src.CopyToAsync(dst);
        }

        if (!string.IsNullOrEmpty(Training.ImagePath))
            File.Delete(Path.Combine(FileSystem.AppDataDirectory, Training.ImagePath));

        Training.ImagePath = fileName;
        ImgSource = ImageSource.FromFile(target);
    }

    public record ExerciseUpdateResult(bool NameOk, bool SeriesOk, bool RepsOk, bool WeightOk);

    public ExerciseUpdateResult TryUpdateExercise(Exercise exercise, string? nameText,
                                                  string? seriesText, string? repsText, string? weightText)
    {
        var name = nameText?.Trim() ?? string.Empty;
        var seriesOk = int.TryParse(seriesText, out var series) && series > 0;
        var repsOk = int.TryParse(repsText, out var reps) && reps > 0;
        var weightOk = int.TryParse(weightText, out var weight) && weight > -1;

        var result = new ExerciseUpdateResult(name.Length is > 0 and <= 40, seriesOk, repsOk, weightOk);
        if (!result.NameOk || !seriesOk || !repsOk || !weightOk) return result;

        exercise.ExerciseName = name;
        exercise.Series = series;
        exercise.Reps = reps;
        exercise.Weight = weight;
        return result;
    }


    [RelayCommand]
    private void AddExercise()
    {
        var name = NewExerciseName?.Trim() ?? string.Empty;
        var seriesReady = int.TryParse(NewExerciseSeries, out var series) && series > 0;
        var repsReady = int.TryParse(NewExerciseReps, out var reps) && reps > 0;
        var weightReady = int.TryParse(NewExerciseWeight, out var weight) && weight > -1;

        if (name.Length is 0 || name.Length > 40)
        {
            NameFrame = new SolidColorBrush(Application.Current?.Resources["Danger"] as Color ?? Colors.Red);
            NameErrorText = "Podaj nazwę ćwiczenia (1-40 znaków)";
            NameError = true;
        }

        if (!seriesReady)
        {
            SerieFrame = new SolidColorBrush(Application.Current?.Resources["Danger"] as Color ?? Colors.Red);
            SerieErrorText = "Podaj liczbę serii";
            SerieError = true;
        }

        if (!repsReady)
        {
            RepsFrame = new SolidColorBrush(Application.Current?.Resources["Danger"] as Color ?? Colors.Red);
            RepsErrorText = "Podaj liczbę powtórzeń";
            RepsError = true;
        }

        if (!weightReady)
        {
            WeightFrame = new SolidColorBrush(Application.Current?.Resources["Danger"] as Color ?? Colors.Red);
            WeightErrorText = "Podaj ciężar";
            WeightError = true;
        }

        if (name.Length is 0 || !seriesReady || !repsReady || !weightReady) return;

        Training.Exercises.Add(new Exercise
        {
            ExerciseName = name,
            Series = series,
            Reps = reps,
            Weight = weight
        });

        NewExerciseName = "";
        NewExerciseReps = "";
        NewExerciseSeries = "";
        NewExerciseWeight = "";
    }

    public void ClearErrors()
    {
        NameError = RepsError = SerieError = WeightError = false;
        NameFrame = SerieFrame = RepsFrame = WeightFrame = Brush.Transparent;
    }
}
