using System;

namespace FitnessTrackerAssignment.Models
{
    public class Swimming : Activity
    {
        private const double BaseKcalPerMinute = 8.0;     // ~8 kcal/min at 130 bpm
        private const double ReferenceHeartRate = 130.0;

        public int Laps { get; private set; }
        public int HeartRate { get; private set; }

        public Swimming(int laps, int heartRate, int durationMinutes)
            : base(durationMinutes)
        {
            if (laps <= 0) throw new ArgumentOutOfRangeException("laps");
            if (heartRate < 40 || heartRate > 220) throw new ArgumentOutOfRangeException("heartRate");
            Laps = laps;
            HeartRate = heartRate;
        }

        public override string Name { get { return "Swimming"; } }

        public override double CalculateCalories()
        {
            return DurationMinutes * BaseKcalPerMinute * (HeartRate / ReferenceHeartRate);
        }

        public override string GetSummary()
        {
            return "Swimming recorded!\n\n" +
                   "Laps: " + Laps.ToString("N0") + "\n" +
                   "Time: " + DurationMinutes + " mins\n" +
                   "Avg heart rate: " + HeartRate + " bpm\n" +
                   "Calories burned: " + CalculateCalories().ToString("0") + " kcal";
        }
    }
}