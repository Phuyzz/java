using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MathBridge.Api.Data;
using MathBridge.Api.Models;
using MathBridge.Api.Services;

namespace MathBridge.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IJwtService _jwt;
        public AuthController(AppDbContext db, IJwtService jwt) { _db = db; _jwt = jwt; }

        public record RegisterRequest(string Email, string Password, string FullName, string Role);
        public record LoginRequest(string Email, string Password);
        public record TokenResponse(string AccessToken);

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            if (await _db.Users.AnyAsync(u => u.Email == req.Email))
                return Problem(statusCode: 409, title: "Email already exists");

            var user = new User {
                Id = Guid.NewGuid(),
                Email = req.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
                FullName = req.FullName,
                Role = req.Role
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return Created("", new { user.Id, user.Email });
        }

        [HttpPost("login")]
        public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginRequest req)
        {
            var user = await _db.Users.SingleOrDefaultAsync(x => x.Email == req.Email);
            if (user == null || user.PasswordHash == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
                return Problem(statusCode: 401, title: "Invalid credentials");

            var access = _jwt.Generate(user.Id, user.Role);
            return Ok(new TokenResponse(access));
        }
    }
}
