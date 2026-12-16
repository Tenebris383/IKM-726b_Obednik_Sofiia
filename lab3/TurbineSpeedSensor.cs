using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    public class SpeedSensor : Sensor
    {
        public SpeedSensor(string name) : base(name)
        {
        }

        public override void ReadValue()
        {
            Value = new Random().NextDouble() * 100;
            Console.WriteLine($"Sensor {Name} measured speed {Value:F0} Rpm.");
        }
    }
}
