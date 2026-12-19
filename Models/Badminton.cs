using System;

namespace FitnessTrackerAssignment.Models
{
    public class Badminton : Activity
    {
        private const double LowKcalPerMin = 5.5;    // cmbLevel index 1
        private const double HighKcalPerMin = 8.0;   // ကျန် index များ

        public int Games { get; private set; }
        public string Intensity { get; private set; }
        private readonly int _intensityIndex;

        public Badminton(int games, string intensity, int intensityIndex, int durationMinutes)
            : base(durationMinutes)
        {
            if (games <= 0) throw new ArgumentOutOfRangeException("games");
            if (intensityIndex <= 0) throw new ArgumentOutOfRangeException("intensityIndex");
            Games = games;
            Intensity = intensity;
            _intensityIndex = intensityIndex;
        }

        public override string Name { get { return "Badminton"; } }

        // kcal per minute depends on intensity level
        public override double CalculateCalories()
        {
            double kcalPerMin = (_intensityIndex == 1) ? LowKcalPerMin : HighKcalPerMin;
            return DurationMinutes * kcalPerMin;
        }

        public override string GetSummary()
        {
            return "Badminton recorded!\n\n" +
                   "Games: " + Games.ToString("N0") + "\n" +
                   "Intensity: " + Intensity + "\n" +
                   "Time: " + DurationMinutes + " mins\n" +
                   "Calories burned: " + CalculateCalories().ToString("0") + " kcal";
        }
    }
}