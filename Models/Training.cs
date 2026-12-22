using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using SQLite;


namespace _177918.Models
{
     public class Training
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string TrainingName { get; set; } = "Nowy Trening";
        public TimeSpan Duration { get; set; }
        public string? ImagePath { get; set; }

        public string DurationText =>
            Duration.TotalHours >= 1
                ? Duration.ToString(@"h\:mm\:ss")
                : $"{(int)Duration.TotalMinutes} min";

        [Ignore]
        public string? ImageFullPath => 
            string.IsNullOrEmpty(ImagePath) ? null : Path.Combine(FileSystem.AppDataDirectory, ImagePath);

        [Ignore]
        public ObservableCollection<Exercise> Exercises { get; } = new();

        public Training Clone() => new()
        {
            Id = Id,
            Date = Date,
            TrainingName = TrainingName,
            Duration = Duration,
            ImagePath = ImagePath,
        };
    }

}
