namespace MathBridge.Api.Models
{
    public class ScheduleSlot
    {
        public long Id { get; set; }
        public Guid TutorId { get; set; }
        public Tutor Tutor { get; set; } = default!;
        public DateTime StartUtc { get; set; }
        public DateTime EndUtc { get; set; }
        public bool IsBooked { get; set; }
    }
}
