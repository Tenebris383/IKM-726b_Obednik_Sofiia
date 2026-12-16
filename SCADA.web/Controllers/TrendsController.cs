using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SCADA.web.Data;
using SCADA.web.Sevices;

namespace SCADA.web.Controllers
{
    [Authorize]
    public class TrendsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly SchemeConfigService _scheme;

        public TrendsController(
            ApplicationDbContext db,
            SchemeConfigService scheme)
        {
            _db = db;
            _scheme = scheme;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Sensors()
        {
            return Json(_scheme.GetSensors());
        }

        [HttpGet]
        public async Task<IActionResult> Data(
            string topic, int minutes = 15)
        {
            if (!_scheme.GetSensors().Any(s => s.Topic == topic))
            {
                return BadRequest();
            }

            minutes = Math.Clamp(minutes, 1, 1440);

            var from = DateTimeOffset.UtcNow.AddMinutes(-minutes);

            var samples = await _db.SensorSamples
                .AsNoTracking()
                .Where(s => s.Topic == topic &&
                            s.MeasuredAtUtc >= from)
                .OrderBy(s => s.MeasuredAtUtc)
                .Select(s => new
                {
                    s.Value,
                    s.Unit,
                    s.MeasuredAtUtc
                })
                .ToListAsync();

            return Json(samples);
        }
    }
}