using Cs_ANXBWQ.Algorithms;
using Cs_ANXBWQ.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Cs_ANXBWQ.Controllers
{
    [Route("api/trails")]
    [ApiController]
    public class TrailsController : ControllerBase
    {
        private readonly TuraDbContext _db;

        public TrailsController(TuraDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var trails = (from t in _db.Trails
                          orderby t.Name
                          select new
                          {
                              t.TrailId,
                              t.Name,
                              t.MarkCode,
                              t.LengthKm,
                              t.Difficulty,
                              RegionName = t.Region.Name
                          }).ToList();

            return Ok(trails);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var trail = (from t in _db.Trails
                         where t.TrailId == id
                         select new
                         {
                             t.TrailId,
                             t.RegionId,
                             t.Name,
                             t.MarkCode,
                             t.LengthKm,
                             t.Difficulty,
                             t.StartLat,
                             t.StartLon,
                             RegionName = t.Region.Name
                         }).FirstOrDefault();

            if (trail == null)
                return NotFound();

            var (from, to) = TrailNameParser.GetEndpoints(trail.Name);
            return Ok(new { trail, From = from, To = to });
        }

        [HttpPost("{id:int}/difficulty")]
        public IActionResult UpdateDifficulty(int id, [FromQuery] byte value)
        {
            if (value < 1 || value > 5)
                return BadRequest("A nehézség 1 és 5 közötti szám lehet.");

            var trail = _db.Trails.Find(id);
            if (trail == null)
                return NotFound();

            trail.Difficulty = value;
            _db.SaveChanges();
            return Ok(new { trail.TrailId, trail.Difficulty });
        }

        [HttpGet("{id:int}/nearest-hut")]
        public IActionResult GetNearestHut(int id)
        {
            var trail = (from t in _db.Trails
                         where t.TrailId == id
                         select t).FirstOrDefault();
            if (trail == null)
                return NotFound();

            var huts = (from h in _db.Huts select h).ToList();

            var nearest = (from h in huts
                           let distance = GeoMath.HaversineKm(
                               (double)trail.StartLat, (double)trail.StartLon,
                               (double)h.Lat, (double)h.Lon)
                           orderby distance
                           select new
                           {
                               h.HutId,
                               h.Name,
                               h.Phone,
                               DistanceKm = Math.Round(distance, 2)
                           }).FirstOrDefault();

            if (nearest == null)
                return NotFound("Nincs ház az adatbázisban.");

            return Ok(nearest);
        }
    }
}
