
using HydroelecricPowerPlant.Systems;
using Models;
using MQTTnet;
using HydroelecricPowerPlant.Mqtt;
using Sensors;
using System.Text.Json;

public class Program
{
    public static async Task Main()
    {
        SensorConfiguration[] sensors = CreateSensors();
        AcutatorConfiguration[] acutators = CreateAcutators(sensors);

        var factory = new MqttClientFactory();
        using var mqttClient = factory.CreateMqttClient();

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer("127.0.0.1", 1883)
            .Build();

        await mqttClient.ConnectAsync(options);
        Console.WriteLine("Connected to MQTT broker.");

        await RunSimulationAsync(mqttClient, sensors, acutators);

        await mqttClient.DisconnectAsync();
    }

    private static SensorConfiguration[] CreateSensors()
    {
        return
        [
            new SensorConfiguration(
                new LevelSensor("Higher level"),
                "hydroelectricPowerPlant/1/sensors/waterBody/upperLevel",
                "m"),

            new SensorConfiguration(
                new LevelSensor("Lower level"),
                "hydroelectricPowerPlant/1/sensors/waterBody/lowerLevel",
                "m"),

            new SensorConfiguration(
                new FlowSensor("Water flow"),
                "hydroelectricPowerPlant/1/sensors/turbine/flow",
                "m3/s"),

            new SensorConfiguration(
                new PressureSensor("Pressure before turbine"),
                "hydroelectricPowerPlant/1/sensors/turbine/pressureBefore",
                "MPa"),

            new SensorConfiguration(
                new PressureSensor("Pressure after turbine"),
                "hydroelectricPowerPlant/1/sensors/turbine/pressureAfter",
                "MPa"),

            new SensorConfiguration(
                new SpeedSensor("Turbine speed"),
                "hydroelectricPowerPlant/1/sensors/turbine/speed",
                "rpm"),

            new SensorConfiguration(
                new VoltageSensor("Voltage of the generator"),
                "hydroelectricPowerPlant/1/sensors/generator/voltage",
                "kV"),

            new SensorConfiguration(
                new CurrentSensor("Current of the generator"),
                "hydroelectricPowerPlant/1/sensors/generator/current",
                "A"),

            new SensorConfiguration(
                new GatePositionSensor("Position of the gate"),
                "hydroelectricPowerPlant/1/sensors/gate/position",
                "%")
        ];
    }

    private static AcutatorConfiguration[] CreateAcutators(
        SensorConfiguration[] sensors)
    {
        Sensor upperLevel = sensors[0].Sensor;
        Sensor generatorVoltage = sensors[6].Sensor;

        return
        [
            new (
                "Spillway",
                new SpillwaySystem(),
                upperLevel,
                "hydroelectricPowerPlant/1/acutators/spillway/state",
                onLevel: 50,
                offLevel: 40,
                onWhenAbove: true),

            new (
                "Excitation",
                new ExcitationSystem(),
                generatorVoltage,
                "hydroelectricPowerPlant/1/acutators/excitation/state",
                onLevel: 8,
                offLevel: 15,
                onWhenAbove: false)
        ];
    }

    private static async Task RunSimulationAsync(
        IMqttClient mqttClient,
        SensorConfiguration[] sensors,
        AcutatorConfiguration[] acutators)
    {
        for (int iteration = 1; iteration<11; iteration++)
        {
            Console.WriteLine($"Iteration {iteration}.");

            foreach (var sensor in sensors)
            {
                await PublicSensorReadingAsync(mqttClient, sensor);
            }

            foreach (var acutator in acutators)
            {
                await UpdateAcutatorAsync(mqttClient, acutator);
            }

            Console.WriteLine();
            await Task.Delay(TimeSpan.FromSeconds(2));
        }
    }

    private static async Task PublicSensorReadingAsync(
        IMqttClient mqttClient,
        SensorConfiguration configuration)
    {
        configuration.Sensor.ReadValue();

        string payload = JsonSerializer.Serialize(new
        {
            value = Math.Round(configuration.Sensor.Value, 2),
            unit = configuration.Unit,
            measuredAtUtc = DateTimeOffset.UtcNow
        });

        var message = new MqttApplicationMessageBuilder()
            .WithTopic(configuration.Topic)
            .WithPayload(payload)
            .Build();

        await mqttClient.PublishAsync(message);

        Console.WriteLine(
            $"Published {configuration.Topic} -> {payload}");
    }

    private static async Task UpdateAcutatorAsync(
        IMqttClient mqttClient,
        AcutatorConfiguration configuration)
    {
        string? reason = configuration.Evaluate();
        bool isOn = configuration.Acutator.IsOn;

        if (reason is null && configuration.PublishedState == isOn)
        {
            return;
        }

        string payload = JsonSerializer.Serialize(new
        {
            isOn = isOn,
            reason = reason ?? "initial state",
            changedAtUtc = DateTimeOffset.UtcNow
        });


        var message = new MqttApplicationMessageBuilder()
            .WithTopic(configuration.Topic)
            .WithPayload(payload)
            .WithRetainFlag()
            .Build();

        await mqttClient.PublishAsync(message);

        configuration.PublishedState = isOn;

        Console.WriteLine(
            $"Published {configuration.Topic} -> {payload}");
    }
}
