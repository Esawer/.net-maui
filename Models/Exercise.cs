using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace _177918.Models
{
     public class Exercise
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int TrainingId { get; set; }
        public string ExerciseName { get; set; } = "";
        public int Series { get; set; }
        public int Reps { get; set; }
        public double Weight { get; set; }

        public Exercise Clone() => new()
        {
            Id = Id,
            TrainingId = TrainingId,
            ExerciseName = ExerciseName,
            Series = Series,
            Reps = Reps,
            Weight = Weight,
        };
    }
}
