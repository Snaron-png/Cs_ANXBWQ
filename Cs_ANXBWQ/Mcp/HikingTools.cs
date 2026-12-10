using Cs_ANXBWQ.Algorithms;
using Cs_ANXBWQ.Models;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;

namespace Cs_ANXBWQ.Mcp
{
    [McpServerToolType]
    public class HikingTools
    {

        [McpServerTool, Description("Az összes túraútvonal listája.")]
        public static string GetAllTrails(TuraDbContext db)
        {
            var trails = (from t in db.Trails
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
            return JsonSerializer.Serialize(trails);
        }

        [McpServerTool, Description("Egy túraútvonal adatai azonosító alapján.")]
        public static string GetTrail(TuraDbContext db, [Description("Az útvonal azonosítója")] int trailId)
        {
            var trail = (from t in db.Trails
                         where t.TrailId == trailId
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
            return trail == null ? "Nincs ilyen útvonal." : JsonSerializer.Serialize(trail);
        }

        [McpServerTool, Description("Egy kulcsosház vagy menedékház adatai azonosító alapján.")]
        public static string GetHut(TuraDbContext db, [Description("A ház azonosítója")] int hutId)
        {
            var hut = (from h in db.Huts
                       where h.HutId == hutId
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
            return hut == null ? "Nincs ilyen ház." : JsonSerializer.Serialize(hut);
        }

        [McpServerTool, Description("Egy ház törlése azonosító alapján.")]
        public static string DeleteHut(TuraDbContext db, [Description("A törlendő ház azonosítója")] int hutId)
        {
            var hut = (from h in db.Huts
                       where h.HutId == hutId
                       select h).FirstOrDefault();
            if (hut == null)
                return "Nincs ilyen ház.";

            db.Huts.Remove(hut);
            db.SaveChanges();
            return $"A(z) {hut.Name} törölve.";
        }

        [McpServerTool, Description("Új kulcsosház felvétele.")]
        public static string AddHut(
            TuraDbContext db,
            [Description("Tájegység azonosítója (Regions)")] int regionId,
            [Description("A ház neve")] string name,
            [Description("Földrajzi szélesség, pl. 47.91")] decimal lat,
            [Description("Földrajzi hosszúság, pl. 18.87")] decimal lon,
            [Description("Férőhely (opcionális)")] int? capacity = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "A név nem lehet üres.";
            if (db.Regions.Find(regionId) == null)
                return "Nincs ilyen tájegység.";

            var hut = new Hut { RegionId = regionId, Name = name, Lat = lat, Lon = lon, Capacity = capacity };
            db.Huts.Add(hut);
            db.SaveChanges();
            return $"Felvéve, azonosító: {hut.HutId}";
        }

        [McpServerTool, Description("Egy útvonal nehézségének módosítása (1–5).")]
        public static string UpdateTrailDifficulty(TuraDbContext db, int trailId, [Description("1 (könnyű) – 5 (nehéz)")] byte difficulty)
        {
            if (difficulty < 1 || difficulty > 5)
                return "A nehézség 1 és 5 közötti szám lehet.";

            var trail = (from t in db.Trails
                         where t.TrailId == trailId
                         select t).FirstOrDefault();
            if (trail == null)
                return "Nincs ilyen útvonal.";

            trail.Difficulty = difficulty;
            db.SaveChanges();
            return $"{trail.Name}: nehézség = {difficulty}";
        }

        [McpServerTool, Description("Egy ház férőhelyének módosítása.")]
        public static string UpdateHutCapacity(TuraDbContext db, int hutId, int capacity)
        {
            if (capacity <= 0)
                return "A férőhely pozitív szám kell legyen.";

            var hut = (from h in db.Huts
                       where h.HutId == hutId
                       select h).FirstOrDefault();
            if (hut == null)
                return "Nincs ilyen ház.";

            hut.Capacity = capacity;
            db.SaveChanges();
            return $"{hut.Name}: férőhely = {capacity}";
        }

        [McpServerTool, Description("Az útvonal kiindulópontjához legközelebbi ház és a távolsága km-ben.")]
        public static string GetNearestHut(TuraDbContext db, int trailId)
        {
            var trail = (from t in db.Trails
                         where t.TrailId == trailId
                         select t).FirstOrDefault();
            if (trail == null)
                return "Nincs ilyen útvonal.";

            var huts = (from h in db.Huts select h).ToList();

            var nearest = (from h in huts
                           let distance = GeoMath.HaversineKm(
                               (double)trail.StartLat, (double)trail.StartLon,
                               (double)h.Lat, (double)h.Lon)
                           orderby distance
                           select new
                           {
                               h.Name,
                               DistanceKm = Math.Round(distance, 2)
                           }).FirstOrDefault();

            return nearest == null ? "Nincs ház az adatbázisban." : JsonSerializer.Serialize(nearest);
        }
    }

}
