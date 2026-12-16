using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    public class Emergency : DiscreteOutput
    {
        public Emergency(string name)
            : base(name)
        {
        }

        public void CheckAll(HydroelectricPowerPlant plant)
        {
            bool emergency = plant.Alarms.Any(a => a.IsEmergency);

            SetValue(emergency);
        }

        public string GetStatus()
        {
            if (Value)
                return "Emergency";

            return "Normal";
        }
    }
}
