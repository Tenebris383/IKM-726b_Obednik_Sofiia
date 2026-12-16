using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    public class FlowSensor : Sensor
    {
        public FlowSensor(string name) : base (name) 
        { 
        }

        public override void ReadValue()
        {
            Value = new Random().NextDouble() * 600;
            Console.WriteLine($"Sensor {Name} measured flow {Value:F2} m3/s.");
        }
    }
}
