using Microsoft.AspNetCore.Mvc;
using SCADA.web.Data;
using SCADA.web.Sevices;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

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

        public async Task<IActionResult> History()
        {
            var samples = await _db.SensorSamples.OrderByDescending(s => s.Id).Take(50).ToListAsync();

            return View(samples);
        }

    }
}
