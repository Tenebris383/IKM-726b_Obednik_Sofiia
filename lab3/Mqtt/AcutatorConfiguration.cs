using Control;
using Models;
using Sensors;

namespace HydroelecricPowerPlant.Mqtt;

public class AcutatorConfiguration
{
    public string Name { get; set; }
    public IAcutator Acutator { get; set; }
    public Sensor ControlSensor { get; set; }
    public string Topic { get; set; }

    // Пороги вмикання та вимикання виконавчого механізму.
    // Різниця між порогами забезпечує гістерезис.
    public double OnLevel { get; set; }
    public double OffLevel { get; set; }

    // true - вмикати при перевищенні OnLevel
    // (відкриття водоскиду при високому рівні води).
    // false - вмикати при зниженні до OnLevel
    // (збудження генератора при низькій напрузі).
    public bool OnWhenAbove { get; set; }

    // Останній стан, опублікований в MQTT
    public bool? PublishedState { get; set; }

    public AcutatorConfiguration(
        string name,
        IAcutator acutator,
        Sensor controlSensor,
        string topic,
        double onLevel,
        double offLevel,
        bool onWhenAbove)
    {
        Name = name;
        Acutator = acutator;
        ControlSensor = controlSensor;
        Topic = topic;
        OnLevel = onLevel;
        OffLevel = offLevel;
        OnWhenAbove = onWhenAbove;
    }

    // Перевірка необхідності перемикання механізму
    public string? Evaluate()
    {
        double value = ControlSensor.Value;

        if (!Acutator.IsOn && ShouldTurnOn(value))
        {
            Acutator.TurnOn();

            return $"{ControlSensor.Name} = {Math.Round(value, 1)}, " +
                   $"{(OnWhenAbove ? "above" : "below")} {OnLevel}";
        }

        if (Acutator.IsOn && ShouldTurnOff(value))
        {
            Acutator.TurnOff();

            return $"{ControlSensor.Name} = {Math.Round(value, 1)}, " +
                   $"back to normal ({OffLevel})";
        }

        return null;
    }

    private bool ShouldTurnOn(double value)
    {
        if (OnWhenAbove)
        {
            return value >= OnLevel;
        }

        return value <= OnLevel;
    }

    private bool ShouldTurnOff(double value)
    {
        if (OnWhenAbove)
        {
            return value <= OffLevel;
        }

        return value >= OffLevel;
    }
}
