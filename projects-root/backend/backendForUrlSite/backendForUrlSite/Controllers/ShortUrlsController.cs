using backendForUrlSite.Data;
using backendForUrlSite.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ShortUrlsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ShortUrlsController(AppDbContext context)
    {
        _context = context;
    }

    private int GetCurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool IsAdmin() => bool.Parse(User.FindFirstValue("IsAdmin")!);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShortUrlDto>>> GetUrls()
    {
        var userId = GetCurrentUserId();
        IQueryable<ShortUrl> query = _context.ShortUrls.Include(u => u.CreatedByUser);

        if (!IsAdmin())
            query = query.Where(u => u.CreatedByUserId == userId);

        var urls = await query.ToListAsync();

        return urls.Select(u => new ShortUrlDto
        {
            Id = u.Id,
            Original = u.OriginalUrl,
            Short = u.ShortCode,
            CreatedBy = u.CreatedByUser.Email,
            CreatedDate = u.CreatedDate.ToString("yyyy-MM-dd")
        }).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<ShortUrlDto>> CreateUrl([FromBody] CreateUrlDto dto)
    {
        var userId = GetCurrentUserId();
        var user = await _context.Users.FindAsync(userId);

        var shortCode = "short.ly/" + Guid.NewGuid().ToString("n").Substring(0, 5);

        var url = new ShortUrl
        {
            OriginalUrl = dto.OriginalUrl,
            ShortCode = shortCode,
            CreatedByUserId = userId,
            CreatedDate = DateTime.Now
        };

        _context.ShortUrls.Add(url);
        await _context.SaveChangesAsync();

        return new ShortUrlDto
        {
            Id = url.Id,
            Original = url.OriginalUrl,
            Short = url.ShortCode,
            CreatedBy = user!.Email,
            CreatedDate = url.CreatedDate.ToString("yyyy-MM-dd")
        };
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUrl(int id)
    {
        var userId = GetCurrentUserId();
        var user = await _context.Users.FindAsync(userId);
        var url = await _context.ShortUrls.FindAsync(id);

        if (url == null) return NotFound();
        if (!IsAdmin() && url.CreatedByUserId != userId) return Forbid();

        _context.ShortUrls.Remove(url);
        await _context.SaveChangesAsync();

        return NoContent();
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
