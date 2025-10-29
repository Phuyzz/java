namespace MathBridge.Api.Models
{
    public class Booking
    {
        public long Id { get; set; }
        public Guid StudentId { get; set; }
        public User Student { get; set; } = default!;
        public Guid TutorId { get; set; }
        public Tutor Tutor { get; set; } = default!;
        public long SlotId { get; set; }
        public ScheduleSlot Slot { get; set; } = default!;
        public string Status { get; set; } = "Pending"; // Pending/Confirmed/Completed/Cancelled
        public string? MeetingUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
