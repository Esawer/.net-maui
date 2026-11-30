using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace _177918.Models
{
     public class Training
    {
        public DateTime Date { get; set; }
        public string TrainingName { get; set; } = "Nowy Trening";
        public string AdditionalText { get; set; } = "";
        public TimeSpan Duration { get; set; }

        public string DurationText =>
            Duration.TotalHours >= 1
                ? Duration.ToString(@"h\:mm\:ss")
                : $"{(int)Duration.TotalMinutes} min";

        public ObservableCollection<Exercise> Exercises { get; } = new();
    }
}
