using System;

namespace FitnessTrackerAssignment.Models
{
    public class Jumping : Activity
    {
        private const double DefaultWeightKg = 70.0;

        public int TotalJumps { get; private set; }
        public int Sets { get; private set; }

        public Jumping(int totalJumps, int sets, int durationMinutes)
            : base(durationMinutes)
        {
            if (totalJumps <= 0) throw new ArgumentOutOfRangeException("totalJumps");
            if (sets <= 0) throw new ArgumentOutOfRangeException("sets");
            TotalJumps = totalJumps;
            Sets = sets;
        }

        public override string Name { get { return "Jumping"; } }

        // MET (jumps per minute အလိုက်) x weight x hours
        public override double CalculateCalories()
        {
            double jumpsPerMin = (double)TotalJumps / DurationMinutes;
            return GetMet(jumpsPerMin) * DefaultWeightKg * (DurationMinutes / 60.0);
        }

        private static double GetMet(double jumpsPerMin)
        {
            if (jumpsPerMin < 40) return 4.0;
            if (jumpsPerMin < 80) return 6.0;
            if (jumpsPerMin < 120) return 8.0;
            return 10.0;
        }

        public override string GetSummary()
        {
            return "Jumping recorded!\n\n" +
                   "Total jumps: " + TotalJumps + "\n" +
                   "Sets: " + Sets + "\n" +
                   "Time: " + DurationMinutes + " mins\n" +
                   "Calories burned: " + CalculateCalories().ToString("0") + " kcal";
        }
    }
}