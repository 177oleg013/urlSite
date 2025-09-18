using backendForUrlSite.Data;
using backendForUrlSite.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ShortUrlsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly string _baseUrl;

    public ShortUrlsController(AppDbContext context, IConfiguration config)
    {
        _context = context;
        // Підтягуємо BaseUrl з appsettings.json або ставимо fallback
        _baseUrl = config["BaseUrl"] ?? $"{Request.Scheme}://{Request.Host}";
    }

    private int GetCurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool IsAdmin() => bool.Parse(User.FindFirstValue("IsAdmin")!);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShortUrlDto>>> GetUrls()
    {
        var userId = GetCurrentUserId();
        var query = _context.ShortUrls.Include(u => u.CreatedByUser).AsQueryable();

        if (!IsAdmin())
            query = query.Where(u => u.CreatedByUserId == userId);

        var urls = await query.ToListAsync();

        return urls.Select(u => new ShortUrlDto
        {
            Id = u.Id,
            Original = u.OriginalUrl,
            Short = $"{_baseUrl}/r/{u.ShortCode}",
            CreatedBy = u.CreatedByUser.Email,
            CreatedDate = u.CreatedDate.ToString("yyyy-MM-dd")
        }).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<ShortUrlDto>> CreateUrl([FromBody] CreateUrlDto dto)
    {
        var userId = GetCurrentUserId();
        var user = await _context.Users.FindAsync(userId);

        var shortCode = await GenerateUniqueShortCode();

        var url = new ShortUrl
        {
            OriginalUrl = dto.OriginalUrl,
            ShortCode = shortCode,
            CreatedByUserId = userId,
            CreatedDate = DateTime.UtcNow
        };

        _context.ShortUrls.Add(url);
        await _context.SaveChangesAsync();

        return new ShortUrlDto
        {
            Id = url.Id,
            Original = url.OriginalUrl,
            Short = $"{_baseUrl}/r/{url.ShortCode}",
            CreatedBy = user!.Email,
            CreatedDate = url.CreatedDate.ToString("yyyy-MM-dd")
        };
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUrl(int id)
    {
        var userId = GetCurrentUserId();
        var url = await _context.ShortUrls.FindAsync(id);

        if (url == null) return NotFound();
        if (!IsAdmin() && url.CreatedByUserId != userId) return Forbid();

        _context.ShortUrls.Remove(url);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("/r/{shortCode}")]
    public async Task<IActionResult> RedirectToOriginal(string shortCode)
    {
        var url = await _context.ShortUrls.FirstOrDefaultAsync(u => u.ShortCode == shortCode);
        if (url == null) return NotFound();

        return Redirect(url.OriginalUrl);
    }

    private async Task<string> GenerateUniqueShortCode(int length = 5)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var rng = new Random();
        string code;

        do
        {
            code = new string(Enumerable.Range(0, length)
                .Select(_ => chars[rng.Next(chars.Length)]).ToArray());
        }
        while (await _context.ShortUrls.AnyAsync(u => u.ShortCode == code));

        return code;
    }
}

public class CreateUrlDto
{
    public string OriginalUrl { get; set; } = null!;
}

public class ShortUrlDto
{
    public int Id { get; set; }
    public string Original { get; set; } = null!;
    public string Short { get; set; } = null!;
    public string CreatedBy { get; set; } = null!;
    public string CreatedDate { get; set; } = null!;
}
