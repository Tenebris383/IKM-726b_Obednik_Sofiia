using Sensors.Entities;

namespace SCADA.web.Sevices
{
    public class SchemeConfigService
    {
        private readonly List<SensorView> _sensors = new List<SensorView>
        {
            new SensorView
            {
                Name = "Upper level", Topic = "hydroelectricPowerPlant/1/sensors/waterBody/upperLevel", X = 15, Y = 30, Min = 30, Max = 60
            },
            new SensorView
            {
                Name = "Lower level", Topic = "hydroelectricPowerPlant/1/sensors/waterBody/lowerLevel", X = 700, Y = 360, Min = 10, Max = 35
            },
            new SensorView
            {
                Name = "Water flow", Topic = "hydroelectricPowerPlant/1/sensors/turbine/flow", X = 205, Y = 235, Min= 100, Max = 150
            },
            new SensorView
            {
                Name = "Pressure before turbine", Topic = "hydroelectricPowerPlant/1/sensors/turbine/pressureBefore", X = 235, Y = 315, Min = 0.3, Max = 0.8
            },
            new SensorView
            {
                Name = "Pressure after turbine", Topic = "hydroelectricPowerPlant/1/sensors/turbine/pressureAfter", X = 500, Y = 360, Min = 0.05, Max = 0.2
            },
            new SensorView
            {
                Name = "Turbine speed", Topic = "hydroelectricPowerPlant/1/sensors/turbine/speed", X = 545, Y = 250, Min = 100, Max = 150
            },
            new SensorView
            {
                Name = "Voltage of the generator", Topic = "hydroelectricPowerPlant/1/sensors/generator/voltage", X = 650, Y = 35, Min = 5, Max = 25
            },
            new SensorView
            {
                Name = "Current of the generator", Topic = "hydroelectricPowerPlant/1/sensors/generator/current", X = 650, Y = 105, Min = 0.2, Max = 1.2
            },
            new SensorView
            {
                Name = "Position of the gate", Topic = "hydroelectricPowerPlant/1/sensors/gate/position", X = 15, Y = 145, Min = 0, Max = 100
            }
        };
        private readonly List<AcutatorView> _acutators = new List<AcutatorView>
        {
            new AcutatorView
            {
                Name = "Spillway", Topic = "hydroelectricPowerPlant/1/acutators/spillway/state", Kind = "water", X = 215, Y = 30
            },
            new AcutatorView
            {
                Name = "Excitation", Topic = "hydroelectricPowerPlant/1/acutators/excitation/state", Kind = "excitation", X = 650, Y = 175
            }
        };

        public IReadOnlyList<AcutatorView> GetAcutators()
        {
            return _acutators;
        }

        public IReadOnlyList<SensorView> GetSensors()
        {
            return _sensors;
        }

        public bool UpdateMin(string topic, int min)
        {
            foreach (SensorView sensor in _sensors)
            {
                if (sensor.Topic == topic)
                {
                    sensor.Min = min;
                    return true;
                }
            }
            return false;
        }
        public bool UpdateMax(string topic, int max)
        {
            foreach (SensorView sensor in _sensors)
            {
                if (sensor.Topic == topic)
                {
                    sensor.Max = max;
                    return true;
                }
            }
            return false;
        }

    }
}
