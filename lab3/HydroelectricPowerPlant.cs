
namespace lab3
{
    public class HydroelectricPowerPlant
    {
        public List<Sensor> Sensors { get; set; }
        public List<Output> Outputs { get; set; }
        public List<Alarm> Alarms { get; set; }

        public bool IsRunning { get; private set; }

        public HydroelectricPowerPlant()
        {
            Sensors = new List<Sensor>();
            Outputs = new List<Output>();
            Alarms = new List<Alarm>();
            IsRunning = false;
        }
        public void CreateAlarms()
        {
            Alarms.Add(new Alarm("Pressure Before Turbine", 0, 30));
            Alarms.Add(new Alarm("Pressure After Turbine", 0, 10));
            Alarms.Add(new Alarm("Upper Water Level", 0, 80));
            Alarms.Add(new Alarm("Tail Water Level", 0, 30));
            Alarms.Add(new Alarm("Water Flow", 0, 500));
            Alarms.Add(new Alarm("Turbine Speed", 0, 300));
            Alarms.Add(new Alarm("Generator Voltage", 0, 100));
            Alarms.Add(new Alarm("Generator Current", 0, 1000));
            Alarms.Add(new Alarm("Gate Position", 0, 100));
        }
        public void CheckAlarms()
        {
            for (int i = 0; i < Alarms.Count; i++)
            {
                Alarms[i].Check(Sensors[i].Value);
            }
        }
        public void Start()
        {
            IsRunning = true;
        }

        public void Stop()
        {
            IsRunning = false;
        }

        public void Monitor()
        {
            foreach (var sensor in Sensors)
            {
                sensor.ReadValue();
            }
        }
    }
}
