using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WorkOut
{
    public class Exercise
    {
        public string ExerciseID { get; set; }
        public string ExerciseName { get; set; }
        public string Intensity { get; set; }
        public string Status { get; set; }

        public Exercise(string exerciseID, string exerciseName, string intensity, string status)
        {
            ExerciseID = exerciseID;
            ExerciseName = exerciseName;
            Intensity = intensity;
            Status = status;
        }

        public override string ToString()
        {
            return $"ID: {ExerciseID}, Name: {ExerciseName}, Intensity: {Intensity}, Status: {Status}";
        }
    }
}
