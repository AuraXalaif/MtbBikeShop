using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MtbBikeShop.Data;
using MtbBikeShop.Data.Entities;
using System.Security.Claims;

namespace MtbBikeShop.Web.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
[IgnoreAntiforgeryToken]
public class RouteController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<RouteController> _logger;

    public RouteController(AppDbContext context, ILogger<RouteController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// 1. Отримання прогресу користувача.
    /// </summary>
    [HttpGet("status")]
    public async Task<IActionResult> GetStatus()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var progress = await _context.RouteProgresses
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.UserId == userId);

        return Ok(new { CurrentNode = progress?.CurrentNode ?? 1 });
    }

    /// <summary>
    /// 2. Розблокування наступного вузла маршруту.
    /// </summary>
    [HttpPost("unlock")]
    public async Task<IActionResult> UnlockNextNode()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var progress = await _context.RouteProgresses
            .FirstOrDefaultAsync(r => r.UserId == userId);

        if (progress == null)
        {
            progress = new RouteProgress { UserId = userId, CurrentNode = 2, LastUpdated = DateTime.Now };
            _context.RouteProgresses.Add(progress);
            _logger.LogInformation("Ініціалізація маршруту для користувача {UserId}", userId);
        }
        else if (progress.CurrentNode < 8)
        {
            progress.CurrentNode++;
            progress.LastUpdated = DateTime.Now;
            _logger.LogInformation("Користувач {UserId} просунувся до вузла {Node}", userId, progress.CurrentNode);
        }
        else
        {
            return BadRequest(new { Message = "Маршрут уже повністю пройдено." });
        }

        await _context.SaveChangesAsync();
        return Ok(new { NewNode = progress.CurrentNode });
    }

    /// <summary>
    /// 3. Скидання прогресу на початкову точку.
    /// </summary>
    [HttpPost("reset")]
    public async Task<IActionResult> ResetProgress()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var progress = await _context.RouteProgresses
            .FirstOrDefaultAsync(r => r.UserId == userId);

        if (progress != null)
        {
            progress.CurrentNode = 1;
            progress.LastUpdated = DateTime.Now;
            _logger.LogWarning("Користувач {UserId} скинув прогрес маршруту.", userId);
        }
        else
        {
            progress = new RouteProgress { UserId = userId, CurrentNode = 1, LastUpdated = DateTime.Now };
            _context.RouteProgresses.Add(progress);
        }

        await _context.SaveChangesAsync();
        return Ok(new { NewNode = progress.CurrentNode });
    }
}