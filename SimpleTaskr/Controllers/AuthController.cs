using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SimpleTaskr.Data;
using SimpleTaskr.Models;

namespace SimpleTaskr.Controllers;

[ApiController]
[Route("[controller]")]
[EnableRateLimiting("auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<UserItem> _passwordHasher;
    private readonly JwtSettings _jwt;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AppDbContext context, IPasswordHasher<UserItem> passwordHasher, IOptions<JwtSettings> jwt, ILogger<AuthController> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwt = jwt.Value;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var normalizedUsername = request.Username.ToUpperInvariant();
        if (await _context.Users.AnyAsync(user => user.NormalizedUsername == normalizedUsername))
        {
            return Conflict(new { message = "That username is already in use." });
        }
        var user = new UserItem { Name = request.Name, Username = request.Username, Role = UserRoles.User };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
        _context.Users.Add(user);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "That username is already in use." });
        }
        return StatusCode(StatusCodes.Status201Created, new { user.Id, user.Name, user.Username, user.Role });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var normalizedUsername = request.Username.ToUpperInvariant();
        var user = await _context.Users.SingleOrDefaultAsync(item => item.NormalizedUsername == normalizedUsername);
        if (user == null || string.IsNullOrEmpty(user.PasswordHash))
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }
        PasswordVerificationResult result;
        try
        {
            result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        }
        catch (FormatException)
        {
            _logger.LogWarning("Account {UserId} has an invalid password hash.", user.Id);
            return Unauthorized(new { message = "Invalid username or password." });
        }
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }
        if (user.Role != UserRoles.User && user.Role != UserRoles.Admin)
        {
            return Forbid();
        }
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            await _context.SaveChangesAsync();
        }
        var expires = DateTimeOffset.UtcNow.AddMinutes(60);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim("role", user.Role)
        };
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SigningKey)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, claims, expires: expires.UtcDateTime, signingCredentials: credentials);
        return Ok(new AuthTokenResponse(user.Id, user.Username, new JwtSecurityTokenHandler().WriteToken(token), "Bearer", expires));
    }
}
