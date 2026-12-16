using System;
using System.Collections.Generic;
using System.Text;

namespace lab3
{
    public class LevelSensor : Sensor
    {
        private readonly bool isUpperLevel;
        public LevelSensor(string name, bool isUpperLevel) : base(name)
        {
            this.isUpperLevel = isUpperLevel;
        }

        public override void ReadValue()
        {
            if (isUpperLevel) 
            {
                Value = new Random().NextDouble() * 80; ;
                Console.WriteLine($"Sensor {Name} measured level {Value:F2} m.");
            }
            else
            {
                Value = new Random().NextDouble() * 60; 
                Console.WriteLine($"Sensor {Name} measured level {Value:F2} m.");
            }
        }

    }
}
