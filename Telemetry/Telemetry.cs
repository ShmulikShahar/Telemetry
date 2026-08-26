using System;
using System.Collections.Generic;
using System.Text;

namespace Telemetry
{
    public class Telemetry
    {
        public Dictionary<int, Stall> stalls = new Dictionary<int, Stall>();
        private double _totalPower = 0;

        public int StallsCount
        {
            get => stalls.Count;
        }
        

        public double TotalPower { 
            get => _totalPower;
            set
            {
                _totalPower = value;
            }
        }

        public Telemetry()
        {
            Init();
        }

        public void UpdateTelemetry(int stallID, double power)
        {
            //Check if exists - and if not add or exception
            double oldPower = stalls[stallID].Power;
            stalls[stallID].Power = power;
            _totalPower += power - oldPower;
        }

        public void Init()
        
        {
            stalls.Add(1, new Stall { StallID = 1, Power = 120.5 });
            stalls.Add(2, new Stall { StallID = 2, Power = 80.0 });

            foreach (KeyValuePair<int, Stall> entry in stalls)
            {
                _totalPower += entry.Value.Power;
            }
        }

        public void PrintMe()
        {
            Console.WriteLine("list all telemetry stalls and power");

            foreach (KeyValuePair<int, Stall> entry in stalls)
            {
                Console.WriteLine("Stall ID: " + entry.Value.StallID + ", Power: " + entry.Value.Power);
            }
            Console.WriteLine("Total Power is:" + TotalPower);
        }
    }
}
