using System;

namespace FitnessTrackerAssignment.Models
{
    public class Cycling : Activity
    {
        private const double DefaultWeightKg = 70.0;   // User weight မရှိသေးလို့ default

        public double DistanceKm { get; private set; }
        public double SpeedKmh { get; private set; }

        public Cycling(double distanceKm, double speedKmh, int durationMinutes)
            : base(durationMinutes)
        {
            if (distanceKm <= 0) throw new ArgumentOutOfRangeException("distanceKm");
            if (speedKmh <= 0) throw new ArgumentOutOfRangeException("speedKmh");
            DistanceKm = distanceKm;
            SpeedKmh = speedKmh;
        }

        public override string Name { get { return "Cycling"; } }

        // MET (speed အလိုက်) x weight x hours
        public override double CalculateCalories()
        {
            return GetMet(SpeedKmh) * DefaultWeightKg * (DurationMinutes / 60.0);
        }

        private static double GetMet(double kmh)
        {
            if (kmh < 16) return 4.0;
            if (kmh < 19) return 6.0;
            if (kmh < 22) return 8.0;
            if (kmh < 26) return 10.0;
            if (kmh < 30) return 12.0;
            return 15.8;
        }

        public override string GetSummary()
        {
            return "Cycling recorded!\n\n" +
                   "Distance: " + DistanceKm.ToString("0.00") + " km\n" +
                   "Average speed: " + SpeedKmh.ToString("0.0") + " km/h\n" +
                   "Time: " + DurationMinutes + " mins\n" +
                   "Calories burned: " + CalculateCalories().ToString("0") + " kcal";
        }
    }
}