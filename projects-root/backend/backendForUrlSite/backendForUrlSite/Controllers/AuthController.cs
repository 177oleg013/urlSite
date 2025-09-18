using backendForUrlSite.Data;
using backendForUrlSite.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    // Конструктор з DI, беремо контекст БД та конфігурацію (для JWT ключа)
    public AuthController(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        // Перевіряємо, чи пароль і підтвердження співпадають
        if (dto.Password != dto.ConfirmPassword)
            return BadRequest("Passwords do not match");

        // Перевіряємо, чи вже є користувач з таким email
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (existingUser != null)
            return BadRequest("User with this email already exists!");

        // Створюємо нового користувача, хешуючи пароль
        var user = new AppUser
        {
            Email = dto.Email,
            PasswordHash = HashPassword(dto.Password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(); // Зберігаємо користувача в БД

        // Генеруємо JWT токен для нового користувача
        var token = GenerateJwtToken(user);

        return Ok(new { user.Id, user.Email, user.IsAdmin, Token = token });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        // Знаходимо користувача по email
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        // Перевіряємо пароль
        if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
            return Unauthorized("Email or password is incorrect!");

        var token = GenerateJwtToken(user);

        return Ok(new { user.Id, user.Email, user.IsAdmin, Token = token });
    }

    [HttpPost("guest-token")]
    [AllowAnonymous]
    public async Task<IActionResult> GetGuestToken()
    {
        // Беремо користувача guest (для анонімних сесій)
        var guestUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == "guest@guest.com");
        if (guestUser == null) return NotFound("Guest user not found");

        var token = GenerateJwtToken(guestUser);
        return Ok(new { Token = token });
    }

    // Хешування пароля через SHA256
    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash); // Зберігаємо хеш як Base64
    }

    private bool VerifyPassword(string password, string hash) => HashPassword(password) == hash;

    // Генерація JWT токена з інформацією про користувача
    private string GenerateJwtToken(AppUser user)
    {
        var key = _config["Jwt:Key"] ?? "super_secret_key_12345678901234567890123456789012";

        // Створюємо клейми для токена
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // ID користувача
            new Claim(ClaimTypes.Email, user.Email), // email
            new Claim("IsAdmin", user.IsAdmin.ToString()) // чи адмін
        };

        // Створюємо токен на 7 днів
        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256
            )
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public class RegisterDto
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
}

public class LoginDto
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}
