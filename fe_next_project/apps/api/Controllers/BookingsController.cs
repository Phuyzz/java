using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MathBridge.Api.Data;
using MathBridge.Api.Models;
using System.Security.Claims;

namespace MathBridge.Api.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    public class BookingsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BookingsController(AppDbContext db) { _db = db; }

        [Authorize]
        [HttpPost("{tutorId:guid}/slots/{slotId:long}/book")]
        public async Task<IActionResult> Book(Guid tutorId, long slotId, [FromBody] string? meetingUrl = null)
        {
            var sub = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(sub)) return Problem(statusCode: 401, title: "Unauthorized");
            var studentId = Guid.Parse(sub);

            var slot = await _db.ScheduleSlots.FirstOrDefaultAsync(s => s.Id == slotId && s.TutorId == tutorId && s.IsBooked == false);
            if (slot == null) return Problem(statusCode: 400, title: "Slot unavailable");

            slot.IsBooked = true;
            var booking = new Booking {
                StudentId = studentId,
                TutorId = tutorId,
                SlotId = slot.Id,
                Status = "Pending",
                MeetingUrl = meetingUrl
            };
            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();
            return Ok(new { booking.Id });
        }
    }
}
