using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    public class CurrentSensor : Sensor
    {
        public CurrentSensor(string name) : base(name)
        {
        }

        public override void ReadValue()
        {
            Value = new Random().NextDouble() * 1200;

            Console.WriteLine($"Sensor {Name} measured current {Value:F2} A.");
        }
    }
}
