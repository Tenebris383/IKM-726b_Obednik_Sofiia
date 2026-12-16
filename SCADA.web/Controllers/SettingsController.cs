using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCADA.web.Sevices;
using MQTTnet;
using MQTTnet.Protocol;
using System.Text.Json;

namespace SCADA.web.Controllers;

[Authorize(Policy = "CanConfigure")]
public class SettingsController : Controller
{
    private readonly SchemeConfigService _scheme;

    public SettingsController(SchemeConfigService scheme)
    {
        _scheme = scheme;
    }
    public IActionResult Index()
    {
        return View(_scheme.GetSensors());
        
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateMax(string topic, int max)
    {
        if (max < -50 || max > 150)
        {
            TempData["Message"] = "Threshold must be between -50 and 150.";
            return RedirectToAction("Index");
        }

        _scheme.UpdateMax(topic, max);
        TempData["Message"] = "Threshold saved by " + User.Identity?.Name;
        return RedirectToAction("Index");
    }

    public IActionResult UpdateMin(string topic, int min)
    {
        if (min < -50 || min > 50)
        {
            TempData["Message"] = "Threshold must be between -50 and 50.";
            return RedirectToAction("Index");
        }

        _scheme.UpdateMin(topic, min);
        TempData["Message"] = "Threshold saved by " + User.Identity?.Name;
        return RedirectToAction("Index");
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ControlActuator(
    string actuator,
    string operation,
    double? onLevel,
    double? offLevel)
    {
        if (actuator != "spillway" &&
            actuator != "excitation")
        {
            return BadRequest();
        }

        if (operation != "ON" &&
            operation != "OFF" &&
            operation != "AUTO" &&
            operation != "SET")
        {
            return BadRequest();
        }

        if (operation == "SET")
        {
            double max = actuator == "spillway" ? 100 : 30;

            if (!ModelState.IsValid ||
                !onLevel.HasValue || !offLevel.HasValue ||
                !double.IsFinite(onLevel.Value) ||
                !double.IsFinite(offLevel.Value) ||
                onLevel < 0 || offLevel < 0 ||
                onLevel > max || offLevel > max ||
                (actuator == "spillway" && onLevel <= offLevel) ||
                (actuator == "excitation" && onLevel >= offLevel))
            {
                TempData["Message"] = "Invalid setpoints.";

                return RedirectToAction("Index");
            }
        }

        try
        {
            var factory = new MqttClientFactory();

            using var client = factory.CreateMqttClient();

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer("127.0.0.1", 1883)
                .Build();

            using var timeout =
                new CancellationTokenSource(
                    TimeSpan.FromSeconds(5));

            await client.ConnectAsync(options, timeout.Token);

            string json = JsonSerializer.Serialize(new
            {
                operation,
                onLevel,
                offLevel
            });

            var message = new MqttApplicationMessageBuilder()
                .WithTopic(
                    $"hydroelectricPowerPlant/1/commands/{actuator}")
                .WithPayload(json)
                .WithQualityOfServiceLevel(
                    MqttQualityOfServiceLevel.AtLeastOnce)
                .Build();

            var result = await client.PublishAsync(
                message, timeout.Token);

            TempData["Message"] = result.IsSuccess
                ? "Command published."
                : "MQTT publication failed.";
        }
        catch (Exception)
        {
            TempData["Message"] = "MQTT connection error.";
        }

        return RedirectToAction("Index");
    }

}
