using Microsoft.AspNetCore.Mvc;
using MovieCatalogAPI.Data;
using MovieCatalogAPI.Models;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace MovieCatalogAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // POST /api/auth/register
        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            // Simple password hashing
            using var sha = SHA256.Create();
            user.PasswordHash = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(user.PasswordHash)));

            _context.Users.Add(user);
            _context.SaveChanges();
            return Ok(user);
        }

        // POST /api/auth/login
        [HttpPost("login")]
        public IActionResult Login(User login)
        {
            using var sha = SHA256.Create();
            var hashed = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(login.PasswordHash)));

            var user = _context.Users.FirstOrDefault(u => u.Email == login.Email && u.PasswordHash == hashed);
            if (user == null) return Unauthorized("Invalid credentials");

            // For now, just return a simple success message
            return Ok(new { message = "Login successful" });
        }
    }
}