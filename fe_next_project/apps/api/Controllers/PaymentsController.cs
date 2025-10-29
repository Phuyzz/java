using Microsoft.AspNetCore.Mvc;
using MathBridge.Api.Data;
using MathBridge.Api.Models;

namespace MathBridge.Api.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _cfg;
        public PaymentsController(AppDbContext db, IConfiguration cfg) { _db = db; _cfg = cfg; }

        // Webhook skeleton with signature check placeholder
        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook()
        {
            using var reader = new StreamReader(Request.Body);
            var body = await reader.ReadToEndAsync();
            var signature = Request.Headers["X-PayOS-Signature"].ToString();
            var secret = _cfg["PAYOS_WEBHOOK_SECRET"] ?? "change-me";

            if (string.IsNullOrEmpty(signature))
                return Problem(statusCode: 401, title: "Missing signature");

            // TODO: verify HMAC using 'secret' and 'body'
            // Map to booking/payment as needed
            var payment = new Payment { Amount = 0, Status = "Paid", ProviderTxn = Guid.NewGuid().ToString() };
            _db.Payments.Add(payment);
            await _db.SaveChangesAsync();
            return Ok(new { ok = true });
        }
    }
}
