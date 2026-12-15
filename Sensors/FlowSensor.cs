
namespace Sensors
{
    public class FlowSensor : Sensor
    {
        public FlowSensor(string name) : base (name) 
        { 
        }

        public override void ReadValue()
        {
            Value = Random.Shared.NextDouble() * 150+30;
            Console.WriteLine($"Sensor {Name} measured flow {Value:F2} m3/s.");
        }
    }
}
