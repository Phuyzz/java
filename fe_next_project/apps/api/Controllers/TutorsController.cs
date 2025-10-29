using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using MathBridge.Api.Data;

namespace MathBridge.Api.Controllers
{
    [ApiController]
    [Route("api/tutors")]
    public class TutorsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IDistributedCache _cache;
        public TutorsController(AppDbContext db, IDistributedCache cache) { _db = db; _cache = cache; }

        [HttpGet("search")]
        public async Task<IActionResult> Search(int page = 0, int pageSize = 10)
        {
            var key = $"tutors:{page}:{pageSize}";
            var cached = await _cache.GetStringAsync(key);
            if (cached != null) return Content(cached, "application/json");

            var data = await _db.Tutors.Include(t => t.User)
                .OrderByDescending(t => t.Rating)
                .Skip(page * pageSize).Take(pageSize)
                .Select(t => new { t.UserId, t.User.FullName, t.Degree, t.ExperienceYears, t.Rating })
                .ToListAsync();

            var json = System.Text.Json.JsonSerializer.Serialize(data);
            await _cache.SetStringAsync(key, json, new DistributedCacheEntryOptions{
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
            });
            return Content(json, "application/json");
        }
    }
}
