using Cs_ANXBWQ.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Cs_ANXBWQ.Controllers
{
    [Route("api/huts")]
    [ApiController]
    public class HutsController : ControllerBase
    {
        private readonly TuraDbContext _db;

        public HutsController(TuraDbContext db)
        {
            _db = db;
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var hut = (from h in _db.Huts
                       where h.HutId == id
                       select new
                       {
                           h.HutId,
                           h.Name,
                           h.Lat,
                           h.Lon,
                           h.Capacity,
                           h.Phone,
                           RegionName = h.Region.Name
                       }).FirstOrDefault();

            return hut == null ? NotFound() : Ok(hut);
        }

        [HttpPost]
        public IActionResult Create([FromBody] HutCreate dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("A név nem lehet üres.");
            if (_db.Regions.Find(dto.RegionId) == null)
                return BadRequest("Nincs ilyen tájegység.");

            var hut = new Hut
            {
                RegionId = dto.RegionId,
                Name = dto.Name,
                Lat = dto.Lat,
                Lon = dto.Lon,
                Capacity = dto.Capacity,
                Phone = dto.Phone
            };

            _db.Huts.Add(hut);
            _db.SaveChanges();
            return Ok(new { hut.HutId, hut.Name });
        }

        [HttpPost("{id:int}/capacity")]
        public IActionResult UpdateCapacity(int id, [FromQuery] int value)
        {
            if (value <= 0)
                return BadRequest("A férőhely pozitív szám kell legyen.");

            var hut = (from h in _db.Huts
                       where h.HutId == id
                       select h).FirstOrDefault();
            if (hut == null)
                return NotFound();

            hut.Capacity = value;
            _db.SaveChanges();
            return Ok(new { hut.HutId, hut.Capacity });
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var hut = _db.Huts.Find(id);
            if (hut == null)
                return NotFound();

            _db.Huts.Remove(hut);
            _db.SaveChanges();
            return Ok();
        }
    }
}
