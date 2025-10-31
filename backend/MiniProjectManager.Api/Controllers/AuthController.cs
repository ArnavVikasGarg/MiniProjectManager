using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniProjectManager.Api.Data;
using MiniProjectManager.Api.DTOs;
using MiniProjectManager.Api.Models;
using MiniProjectManager.Api.Services;

namespace MiniProjectManager.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly PasswordHasher _hasher;
        private readonly JwtTokenService _jwt;

        public AuthController(AppDbContext db, PasswordHasher hasher, JwtTokenService jwt)
        {
            _db = db; _hasher = hasher; _jwt = jwt;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
        {
            if (await _db.Users.AnyAsync(u => u.Email == request.Email))
                return Conflict("Email already registered");

            var user = new User
            {
                Email = request.Email,
                PasswordHash = _hasher.Hash(request.Password)
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var token = _jwt.Generate(user);
            return new AuthResponse { Token = token, Email = user.Email };
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null || !_hasher.Verify(request.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            var token = _jwt.Generate(user);
            return new AuthResponse { Token = token, Email = user.Email };
        }
    }
}


