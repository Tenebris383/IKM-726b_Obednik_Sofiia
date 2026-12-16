using Microsoft.IdentityModel.Tokens;
using MQTTnet;
using Sensors.Entities;
using System.Text.Json;
using SCADA.web.Notifications;
namespace SCADA.web.Sevices;

public class MQTTListener : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions =
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    private readonly LiveValuesCache _cache;
    private readonly AcutatorStateCache _acutatorCache;
    private readonly AlarmMonitor _alarms;
    private readonly IConfiguration _config;
    private readonly ILogger<MQTTListener> _logger;

    public MQTTListener(LiveValuesCache cache, AcutatorStateCache acutatorCache, AlarmMonitor alarms, IConfiguration config, ILogger<MQTTListener> logger)
    {
        _cache = cache;
        _acutatorCache = acutatorCache;
        _alarms = alarms;
        _config = config;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        MqttClientFactory factory = new MqttClientFactory();
        using IMqttClient client = factory.CreateMqttClient();
        client.ApplicationMessageReceivedAsync += OnMessageReceivedAsync;
        MqttClientOptions options = new MqttClientOptionsBuilder()
        .WithTcpServer(_config["Mqtt:Host"],
        int.Parse(_config["Mqtt:Port"]!))
        .Build();

        while (!client.IsConnected && !stoppingToken.IsCancellationRequested)
        {
            try
            {
                await client.ConnectAsync(options, stoppingToken);
                _logger.LogInformation("Connected to MQTT broker");
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Broker is unavaible ({Message}), repeat in 5 s", ex.Message);

                await Task.Delay(5000, stoppingToken);
            }
        }
        MqttClientSubscribeOptions subscribeOptions =
        factory.CreateSubscribeOptionsBuilder()
        .WithTopicFilter(_config["Mqtt:TopicFilter"]!)
        .WithTopicFilter(_config["Mqtt:AcutatorTopicFilter"]!)
        .Build();
        await client.SubscribeAsync(subscribeOptions, stoppingToken);
        _logger.LogInformation("Subscribed on {Filter}",
        _config["Mqtt:TopicFilter"]);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
    private async Task OnMessageReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
    {
        try
        {
            string topic = e.ApplicationMessage.Topic;
            string json = e.ApplicationMessage.ConvertPayloadToString();
            if (topic.Contains("/acutators/"))
            {
                AcutatorPayload? acutatorPayload =
                    JsonSerializer.Deserialize<AcutatorPayload>(json, JsonOptions);
                if (acutatorPayload is not null)
                {
                    _acutatorCache.Update(new AcutatorState
                    {
                        Topic = topic,
                        IsOn = acutatorPayload.IsOn,
                        Reason = acutatorPayload.Reason,
                        ChangedAtUtc = acutatorPayload.ChangedAtUtc
                    });
                }

                return;
            }
            MqttPayload? payload = JsonSerializer.Deserialize<MqttPayload>
            (json, JsonOptions);
            if (payload is not null)
            {
                SensorReading reading = new SensorReading
                {
                    Topic = topic,
                    Value = payload.Value,
                    Unit = payload.Unit,
                    MeasuredAtUtc = payload.MeasuredAtUtc
                };
                _cache.Update(reading);
                await _alarms.CheckAsync(reading);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Не вдалося обробити повідомлення");
        }
    }

    private class MqttPayload
    {
        public double Value { get; set; }
        public string Unit { get; set; } = "";
        public DateTimeOffset MeasuredAtUtc { get; set; }
    }
    private class AcutatorPayload
    {
        public bool IsOn { get; set; }
        public string Reason { get; set; } = "";
        public DateTimeOffset ChangedAtUtc { get; set; }
    }
}


