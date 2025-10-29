namespace MathBridge.Api.Models
{
    public class Tutor
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = default!;
        public string? Bio { get; set; }
        public string? Degree { get; set; }
        public int ExperienceYears { get; set; }
        public decimal Rating { get; set; }
        public ICollection<ScheduleSlot> Slots { get; set; } = new List<ScheduleSlot>();
    }
}
