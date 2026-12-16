using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    public class GatePositionSensor : Sensor
    {
        public GatePositionSensor(string name) : base(name)
        {
        }
        public override void ReadValue()
        {
            Value = new Random().NextDouble() * 100;
            Console.WriteLine($"Sensor {Name} is open {Value:F0} %.");
        }
    }
}
