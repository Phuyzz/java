namespace MathBridge.Api.Models
{
    public class Payment
    {
        public long Id { get; set; }
        public long BookingId { get; set; }
        public Booking Booking { get; set; } = default!;
        public int Amount { get; set; }
        public string Currency { get; set; } = "VND";
        public string Provider { get; set; } = "PayOS";
        public string? ProviderTxn { get; set; }
        public string Status { get; set; } = "Init"; // Init/Paid/Failed/Refunded
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
