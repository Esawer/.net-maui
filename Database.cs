using _177918.Models;
using SQLite;

namespace _177918;

public sealed class Database
{
    private SQLiteConnection? _connection;
    public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, "trainings.db3");
    private SQLiteConnection Connection => _connection ??= new SQLiteConnection(DatabasePath);

    public List<Training> GetAll()
    {
        var connection = Connection;
        connection.CreateTable<Training>();
        connection.CreateTable<Exercise>();

        var trainings = connection.Table<Training>().ToList();
        var exercises = connection.Table<Exercise>().ToList();

        foreach (var training in trainings)
        {
            foreach (var exercise in exercises.Where(e => e.TrainingId == training.Id))
            {
                training.Exercises.Add(exercise);
            }
        }

        return trainings;
    }

    public void Save(Training training)
    {
        var connection = Connection;
        connection.CreateTable<Training>();
        connection.CreateTable<Exercise>();

        connection.RunInTransaction(() =>
        {
            connection.Insert(training);   

            foreach (var exercise in training.Exercises)
            {
                exercise.TrainingId = training.Id;
                connection.Insert(exercise);
            }
        });
    }

    public void Update(Training training)
    {
        var connection = Connection;
        connection.CreateTable<Training>();
        connection.CreateTable<Exercise>();
        connection.RunInTransaction(() =>
        {
            connection.Update(training);
            foreach (var exercise in training.Exercises)
            {
                exercise.TrainingId = training.Id;
                if (exercise.Id == 0)
                {
                    connection.Insert(exercise);
                }
                else
                {
                    connection.Update(exercise);
                }
            }
        });
    }

    public void DeleteExercise(Exercise exercise)
    {
        var connection = Connection;
        connection.CreateTable<Training>();
        connection.CreateTable<Exercise>();
        connection.RunInTransaction(() =>
        {
            connection.Delete(exercise);
        });
    }

    public void UpdateExercise(Exercise exercise)
    {
        var connection = Connection;
        connection.CreateTable<Training>();
        connection.CreateTable<Exercise>();
        connection.RunInTransaction(() =>
        {
            connection.Update(exercise);
        });
    }

    public void Delete(Training training)
    {
        var connection = Connection;
        connection.CreateTable<Training>();
        connection.CreateTable<Exercise>();
        connection.RunInTransaction(() =>
        {
            connection.Delete(training);
            foreach (var exercise in training.Exercises)
            {
                connection.Delete(exercise);
            }
        });
    }
}
                