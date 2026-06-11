using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MtbBikeShop.Data;
using MtbBikeShop.Data.Entities;

namespace MtbBikeShop.Web.Controllers;

public class ForumController : Controller
{
    private readonly AppDbContext _context;

    public ForumController(AppDbContext context)
    {
        _context = context;
    }

    // 1. Головна сторінка форуму з переліком тем
    public async Task<IActionResult> Index()
    {
        var topics = await _context.ForumTopics
            .Include(t => t.User)
            .Include(t => t.Posts) 
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return View(topics);
    }

    // 2. Перегляд конкретної теми з усіма повідомленнями
    public async Task<IActionResult> Topic(int id)
    {
        var topic = await _context.ForumTopics
            .Include(t => t.User)
            .Include(t => t.Posts)
                .ThenInclude(p => p.User) 
            .FirstOrDefaultAsync(t => t.Id == id);

        if (topic == null) 
        {
            return NotFound();
        }

        return View(topic);
    }

    // 3. Створення нової теми (POST-обробка, тільки для авторизованих)
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTopic(string title, string firstMessage)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(firstMessage) || userIdString == null)
        {
            return RedirectToAction(nameof(Index));
        }

        // Конвертація userId з string в int для збереження у базі даних
        int currentUserId = int.Parse(userIdString);

        // Створюємо саму тему
        var topic = new ForumTopic
        {
            Title = title,
            UserId = currentUserId,
            CreatedAt = DateTime.UtcNow
        };
        _context.ForumTopics.Add(topic);
        await _context.SaveChangesAsync(); 

        // Створюємо перше повідомлення (тіло поста) в цій темі
        var post = new ForumPost
        {
            ForumTopicId = topic.Id,
            UserId = currentUserId,
            Content = firstMessage,
            CreatedAt = DateTime.UtcNow
        };
        _context.ForumPosts.Add(post);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Topic), new { id = topic.Id });
    }

    // 4. Додавання відповіді до теми 
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPost(int topicId, string content)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(content) || userIdString == null)
        {
            return RedirectToAction(nameof(Topic), new { id = topicId });
        }

        int currentUserId = int.Parse(userIdString);

        var post = new ForumPost
        {
            ForumTopicId = topicId,
            UserId = currentUserId,
            Content = content,
            CreatedAt = DateTime.UtcNow
        };

        _context.ForumPosts.Add(post);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Topic), new { id = topicId });
    }
}