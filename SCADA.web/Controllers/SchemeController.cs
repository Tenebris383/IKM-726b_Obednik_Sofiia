using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCADA.web.Data;
using SCADA.web.Sevices;
using System.Globalization;
using System.Text;

namespace SCADA.web.Controllers
{
    [Authorize]
    public class SchemeController : Controller
    {
        private readonly LiveValuesCache _cache;
        private readonly AcutatorStateCache _acutatorCache;
        private readonly SchemeConfigService _scheme;
        private readonly ApplicationDbContext _db;

        public SchemeController(LiveValuesCache cache, AcutatorStateCache acutatorCache, SchemeConfigService scheme, ApplicationDbContext db)
        {
            _cache = cache;
            _acutatorCache = acutatorCache;
            _scheme = scheme;
            _db = db;
        }
        public IActionResult Index()
        {
            ViewBag.Acutators = _scheme.GetAcutators();
            return View(_scheme.GetSensors());
        }

        [HttpGet]
        public IActionResult Acutators()
        {
            return Json(_acutatorCache.GetAll());
        }
        public IActionResult Current()
        {
            return Json(_cache.GetAll());
        }

        [HttpPost]
        [Authorize(Policy = "CanReadSavings")]

        public async Task<IActionResult> Save()
        {
            string userName = User.Identity?.Name ?? "unknown";
            foreach (var sensor in _cache.GetAll()) 
            {
                _db.SensorSamples.Add(new SensorSample
                {

                     Topic = sensor.Topic,
                     Value = sensor.Value,
                     Unit = sensor.Unit,
                     MeasuredAtUtc = sensor.MeasuredAtUtc,
                     SavedBy = userName

                });
            }

            await _db.SaveChangesAsync();

            return RedirectToAction("History");
        }

        [HttpGet]
        public async Task<IActionResult> History(string? topic, DateTime? from, DateTime? to)
        {
            ViewBag.Sensors = _scheme.GetSensors();
            ViewBag.SelectedTopic = topic;
            ViewBag.From = from?.ToString("yyyy-MM-ddTHH:mm");
            ViewBag.To = to?.ToString("yyyy-MM-ddTHH:mm");

            var samples = await FilterHistory(topic, from, to)
                .OrderByDescending(s => s.MeasuredAtUtc)
                .ToListAsync();

            return View(samples);
        }
        private IQueryable<SensorSample> FilterHistory(string? topic, DateTime? from,DateTime? to)
        {
            var query = _db.SensorSamples.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(topic))
            {
                query = query.Where(s => s.Topic == topic);
            }

            if (from.HasValue)
            {
                var fromUtc = new DateTimeOffset(
                    DateTime.SpecifyKind(
                        from.Value, DateTimeKind.Local))
                    .ToUniversalTime();

                query = query.Where(
                    s => s.MeasuredAtUtc >= fromUtc);
            }

            if (to.HasValue)
            {
                var toUtc = new DateTimeOffset(
                    DateTime.SpecifyKind(
                        to.Value, DateTimeKind.Local))
                    .ToUniversalTime()
                    .AddMinutes(1);

                query = query.Where(
                    s => s.MeasuredAtUtc < toUtc);
            }

            return query;
        }
        [HttpGet]
        public async Task<IActionResult> ExportCsv(
    string? topic,
    DateTime? from,
    DateTime? to)
        {
            var samples = await FilterHistory(topic, from, to)
                .OrderByDescending(s => s.MeasuredAtUtc)
                .ToListAsync();

            var sensors = _scheme.GetSensors()
                .ToDictionary(s => s.Topic, s => s.Name);

            var csv = new StringBuilder();

            csv.AppendLine(
                "Time;Sensor;Topic;Value;Unit;Saved by");

            foreach (var sample in samples)
            {
                string sensorName = sensors.TryGetValue(
                    sample.Topic, out var name)
                    ? name
                    : sample.Topic;

                csv.AppendLine(string.Join(";",
                    EscapeCsv(sample.MeasuredAtUtc
                        .ToLocalTime()
                        .ToString("dd.MM.yyyy HH:mm:ss")),

                    EscapeCsv(sensorName),

                    EscapeCsv(sample.Topic),

                    sample.Value.ToString(
                        CultureInfo.GetCultureInfo("uk-UA")),

                    EscapeCsv(sample.Unit),

                    EscapeCsv(sample.SavedBy)
                ));
            }

            var encoding = new UTF8Encoding(true);

            byte[] bytes = encoding.GetPreamble()
                .Concat(encoding.GetBytes(csv.ToString()))
                .ToArray();

            string fileName =
                $"SensorHistory_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.csv";

            return File(
                bytes,
                "text/csv; charset=utf-8",
                fileName);
        }

        private static string EscapeCsv(string value)
        {
            value ??= "";

            if (value.Length > 0 &&
                "=+-@\t\r\n".Contains(value[0]))
            {
                value = "'" + value;
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

    }
}
