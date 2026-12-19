using System;

namespace FitnessTrackerAssignment.Models
{
    public class Yoga : Activity
    {
        private const double BeginnerKcalPerMin = 3.0;
        private const double AdvancedKcalPerMin = 5.0;

        public int Poses { get; private set; }
        public string Level { get; private set; }

        public Yoga(int poses, string level, int durationMinutes)
            : base(durationMinutes)
        {
            if (poses <= 0) throw new ArgumentOutOfRangeException("poses");
            if (string.IsNullOrWhiteSpace(level)) throw new ArgumentException("level is required.");
            Poses = poses;
            Level = level;
        }

        public override string Name { get { return "Yoga"; } }

        // Beginner ~3 kcal/min, Advanced ~5 kcal/min
        public override double CalculateCalories()
        {
            double kcalPerMin = (Level == "Advanced") ? AdvancedKcalPerMin : BeginnerKcalPerMin;
            return DurationMinutes * kcalPerMin;
        }

        public override string GetSummary()
        {
            return "Yoga recorded!\n\n" +
                   "Poses: " + Poses.ToString("N0") + "\n" +
                   "Level: " + Level + "\n" +
                   "Time: " + DurationMinutes + " mins\n" +
                   "Calories burned: " + CalculateCalories().ToString("0") + " kcal";
        }
    }
}