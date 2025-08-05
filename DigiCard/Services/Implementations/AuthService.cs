using DigiCard.Data;
using DigiCard.DTOs.Auth;
using DigiCard.Models;
using DigiCard.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using DigiCard.Constants;

namespace DigiCard.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(AppDbContext context, IJwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            // Check if user already exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email || u.UserName == request.UserName || u.NationalId == request.NationalId || u.PhoneNumber == request.PhoneNumber);

            if (existingUser != null)
                throw new Exception("User with this email, username,phone number or national ID already exists");

            // Hash password
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // Create new user
            var user = new User
            {
                GUID = Guid.NewGuid(),
                NationalId = request.NationalId,
                UserName = request.UserName,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                PhoneNumber = request.PhoneNumber,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                Role = string.IsNullOrEmpty(request.Role) ? "User" : request.Role // use role from request or default
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Generate JWT token
            var token = _jwtTokenGenerator.GenerateToken(user.GUID.ToString(), user.Email, user.UserName, user.Role);

            return new RegisterResponse
            {
                UserId = user.GUID,
                Email = user.Email,
                UserName = user.UserName,
                Role = user.Role,         // assuming you added Role in User model and set it (currently missing)
                CreatedAt = user.CreatedAt
                // optionally: AccessToken = token
            };
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            // Find user by identifier (email, username, or national ID)
            User user = null;

            if (IsValidEmail(request.Identifier))
                user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Identifier);
            else if (IsNumeric(request.Identifier))
                user = await _context.Users.FirstOrDefaultAsync(u => u.NationalId == request.Identifier);
            else
                user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == request.Identifier);

            if (user == null || !user.IsActive)
                throw new Exception("Invalid credentials");

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                throw new Exception("Invalid credentials");

            // Generate JWT token
            var token = _jwtTokenGenerator.GenerateToken(user.GUID.ToString(), user.Email, user.UserName, user.Role);

            return new LoginResponse
            {
                Token = token,
                Email = user.Email,
                UserName = user.UserName,
                Role = user.Role,  // ← Add this
                ExpiresAt = DateTime.UtcNow.AddMinutes(15)  // ← Add this
            };
        }

        private bool IsValidEmail(string email)
        {
            return email.Contains("@");
        }

        private bool IsNumeric(string value)
        {
            return value.All(char.IsDigit);
        }
    }
}