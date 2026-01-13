using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using EverlumeJewelry.Data;
using EverlumeJewelry.DTOs;
using EverlumeJewelry.Models;

namespace EverlumeJewelry.Controllers.Api
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
        {
            // Validate
            if (request.Password != request.ConfirmPassword)
            {
                return BadRequest(new AuthResponse 
                { 
                    Success = false, 
                    Message = "Passwords do not match" 
                });
            }

            // Check existing user
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);
                
            if (existingUser != null)
            {
                return BadRequest(new AuthResponse 
                { 
                    Success = false, 
                    Message = "Email already registered" 
                });
            }

            // Create user
            var user = new User
            {
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                PhoneNumber = request.PhoneNumber,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Return success
            var userResponse = new UserResponse
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IsEmailVerified = user.IsEmailVerified,
                PhoneNumber = user.PhoneNumber
            };

            return Ok(new AuthResponse 
            { 
                Success = true, 
                Message = "Registration successful",
                User = userResponse
            });
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return Unauthorized(new AuthResponse 
                { 
                    Success = false, 
                    Message = "Invalid email or password" 
                });
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Create user response
            var userResponse = new UserResponse
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IsEmailVerified = user.IsEmailVerified,
                PhoneNumber = user.PhoneNumber
            };

            return Ok(new AuthResponse 
            { 
                Success = true, 
                Message = "Login successful",
                User = userResponse
            });
        }
    }
}