using LearnAI.Data.Context;
using LearnAI.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace LearnAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly LearnAIDbContext _db;
        private readonly PasswordHasher<AppUserModel> _passwordHasher;

        public AuthController(LearnAIDbContext db)
        {
            _db = db;
            _passwordHasher = new PasswordHasher<AppUserModel>();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest? request, CancellationToken cancellationToken = default)
        {
            if (request == null || !ModelState.IsValid)
            {
                return BadRequest(new { Error = "Please provide valid registration details." });
            }

            string normalizedEmail = request.Email.Trim().ToLowerInvariant();

            bool emailExists = await _db.Users
                .IgnoreQueryFilters()
                .AnyAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);

            if (emailExists)
            {
                return Conflict(new { Error = "An account with this email already exists." });
            }

            var user = new AppUserModel
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = normalizedEmail,
                Phone = request.Phone.Trim(),
                PasswordHash = string.Empty
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync(cancellationToken);

            return Ok(new
            {
                uid = user.Uid,
                firstName = user.FirstName,
                lastName = user.LastName,
                email = user.Email,
                phone = user.Phone
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest? request, CancellationToken cancellationToken = default)
        {
            if (request == null || !ModelState.IsValid)
            {
                return BadRequest(new { Error = "Email and password are required." });
            }

            string normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);

            if (user == null)
            {
                return Unauthorized(new { Error = "Invalid email or password." });
            }

            var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (verification == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new { Error = "Invalid email or password." });
            }

            return Ok(new
            {
                uid = user.Uid,
                firstName = user.FirstName,
                lastName = user.LastName,
                email = user.Email,
                phone = user.Phone
            });
        }
    }

    public class RegisterRequest
    {
        [Required, MaxLength(100)]
        public required string FirstName { get; set; }

        [Required, MaxLength(100)]
        public required string LastName { get; set; }

        [Required, EmailAddress, MaxLength(256)]
        public required string Email { get; set; }

        [Required, MaxLength(20)]
        public required string Phone { get; set; }

        [Required, MinLength(6)]
        public required string Password { get; set; }
    }

    public class LoginRequest
    {
        [Required, EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }
    }
}
