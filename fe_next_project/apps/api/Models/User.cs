namespace MathBridge.Api.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = default!;
        public string? PasswordHash { get; set; }
        public string FullName { get; set; } = default!;
        public string Role { get; set; } = "Student"; // Admin/Tutor/Student/Parent
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Tutor? Tutor { get; set; }
    }
}
