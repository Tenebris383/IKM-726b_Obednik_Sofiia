using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    public class PressureSensor : Sensor
    {
        private readonly bool isBeforeTurbine;
        public PressureSensor(string name, bool isBeforeTurbine) : base(name)
        {
            this.isBeforeTurbine = isBeforeTurbine;
        }

        public override void ReadValue()
        {
            if (this.isBeforeTurbine)
            {
                Value = new Random().NextDouble() * 20;
                Console.WriteLine($"Sensor {Name} measured pressure {Value:F2} Mpa.");
            }
            else
            {
                Value = new Random().NextDouble() * 8;
                Console.WriteLine($"Sensor {Name} measured pressure {Value:F2} Mpa.");
            }

        }
    }

}
