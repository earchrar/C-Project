using System;

namespace FitnessTrackerAssignment.Models
{
    public class Walking : Activity
    {
        private const double KcalPerStep = 0.04;   // Magic number မဖြစ်အောင် constant ထား

        public int Steps { get; private set; }
        public double DistanceKm { get; private set; }

        public Walking(int steps, double distanceKm, int durationMinutes)
            : base(durationMinutes)               // Constructor chaining
        {
            if (steps <= 0) throw new ArgumentOutOfRangeException("steps");
            if (distanceKm <= 0) throw new ArgumentOutOfRangeException("distanceKm");
            Steps = steps;
            DistanceKm = distanceKm;
        }

        public override string Name { get { return "Walking"; } }

        public override double CalculateCalories()
        {
            return Steps * KcalPerStep;
        }

        // Walking အတွက်ပဲ ထူးခြားတဲ့ summary
        public override string GetSummary()
        {
            return "Walking recorded!\n\n" +
                   "Steps: " + Steps.ToString("N0") + "\n" +
                   "Distance: " + DistanceKm.ToString("0.00") + " km\n" +
                   "Time: " + DurationMinutes + " mins\n" +
                   "Calories burned: " + CalculateCalories().ToString("0") + " kcal";
        }
    }
}