using System;

namespace FitnessTrackerAssignment.Models
{
    
    public abstract class Activity
    {
        public abstract string Name { get; }
        public abstract double CalculateCalories();

        public int DurationMinutes { get; private set; }

        protected Activity(int durationMinutes)
        {
            if (durationMinutes <= 0)
                throw new ArgumentOutOfRangeException("durationMinutes", "Duration must be greater than 0.");
            DurationMinutes = durationMinutes;
        }

        public virtual string GetSummary()
        {
            return Name + " recorded!\n\n" +
                   "Time: " + DurationMinutes + " mins\n" +
                   "Calories burned: " + CalculateCalories().ToString("0") + " kcal";
        }
    }
}