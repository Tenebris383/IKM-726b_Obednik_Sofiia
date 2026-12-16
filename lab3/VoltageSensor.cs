using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    public class VoltageSensor : Sensor
    {
        public VoltageSensor(string name) : base(name)
        {
        }

        public override void ReadValue()
        {
            Value = new Random().NextDouble() * 100;

            Console.WriteLine($"Sensor {Name} measured voltage {Value:F2} kV.");
        }
    }
}
