using System.Collections.ObjectModel;
using _177918.Models;

namespace _177918;

public static class TrainingStore
{
    private static readonly Database _database = new();
    private static bool _loaded;

    public static ObservableCollection<Training> All { get; } = new(){};

    public static void Load()
    {
        if (_loaded) return;

        var trainings = _database.GetAll();
        foreach (var training in trainings)
        {
            All.Add(training);
        }
        _loaded = true;
    }

    public static void Save(Training training) => _database.Save(training);
    public static void Update(Training training) => _database.Update(training);
    public static void Delete(Training training)
    {
        _database.Delete(training);
        All.Remove(training);
    }
    public static void DeleteExercise(Exercise exercise) => _database.DeleteExercise(exercise);
}
