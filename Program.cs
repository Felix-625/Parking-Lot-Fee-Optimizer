using System;
using System.Collections.Generic;

namespace ParkingFeeOptimizer
{
    class ParkingSession
    {
        public DateTime Entry { get; set; }
        public DateTime Exit { get; set; }

        public ParkingSession(string entryTime, string exitTime)
        {
            Entry = DateTime.Parse(entryTime);
            Exit = DateTime.Parse(exitTime);

            if (Exit <= Entry)
                throw new ArgumentException("Exit time must be after entry time.");
        }

        // Hours parked (rounded up)
        public int GetTotalHours()
        {
            double hours = (Exit - Entry).TotalHours;
            return (int)Math.Ceiling(hours);
        }

        public decimal FeeHourly(decimal hourlyRate)
        {
            return GetTotalHours() * hourlyRate;
        }

        public decimal FeeFlat(decimal flatRate)
        {
            return flatRate;
        }

        public decimal FeeProgressive(decimal firstHourRate, decimal additionalRate)
        {
            int hours = GetTotalHours();
            if (hours <= 1)
                return firstHourRate;
            return firstHourRate + (hours - 1) * additionalRate;
        }

        public (string plan, decimal fee) GetCheapest(decimal hourlyRate, decimal flatRate, decimal firstHourRate, decimal additionalRate)
        {
            var fees = new Dictionary<string, decimal>
            {
                { "Hourly", FeeHourly(hourlyRate) },
                { "Flat", FeeFlat(flatRate) },
                { "Progressive", FeeProgressive(firstHourRate, additionalRate) }
            };

            decimal min = decimal.MaxValue;
            string bestPlan = "";
            foreach (var kvp in fees)
            {
                if (kvp.Value < min)
                {
                    min = kvp.Value;
                    bestPlan = kvp.Key;
                }
            }

            return (bestPlan, min);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Fee schedule
            decimal hourlyRate = 5m;
            decimal flatRate = 20m;
            decimal progressiveFirst = 5m;
            decimal progressiveAdditional = 4m;

            // Sample parking sessions
            List<ParkingSession> sessions = new List<ParkingSession>
            {
                new ParkingSession("2025-08-16 08:00", "2025-08-16 09:20"), // ~1.3h → 2h
                new ParkingSession("2025-08-16 10:00", "2025-08-16 15:30"), // ~5.5h → 6h
                new ParkingSession("2025-08-16 18:00", "2025-08-16 18:40")  // <1h
            };

            Console.WriteLine("Parking Fee Optimization:\n");

            foreach (var s in sessions)
            {
                var best = s.GetCheapest(hourlyRate, flatRate, progressiveFirst, progressiveAdditional);
                Console.WriteLine($"Session: {s.Entry:t} → {s.Exit:t} ({s.GetTotalHours()} hrs)");
                Console.WriteLine($" Best Plan: {best.plan}, Fee = ${best.fee}\n");
            }
        }
    }
}

