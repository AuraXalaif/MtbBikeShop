using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MtbBikeShop.Data;
using MtbBikeShop.Data.Entities;
using MtbBikeShop.Web.Models;

namespace MtbBikeShop.Web.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    // МОДЕРНИЗИРОВАННЫЙ МЕТОД: Поддержка фильтрации цен и размеров рамы
    public async Task<IActionResult> Index(string? searchString, int? categoryId, decimal? minPrice, decimal? maxPrice, string[]? frameSizes)
    {
        // Извлекаем категории для построения Sidebar
        ViewBag.Categories = await _context.Categories.ToListAsync();
        
        ViewData["CurrentSearch"] = searchString;
        ViewData["CurrentCategory"] = categoryId;
        ViewData["CurrentMinPrice"] = minPrice;
        ViewData["CurrentMaxPrice"] = maxPrice;
        ViewData["CurrentFrameSizes"] = frameSizes ?? Array.Empty<string>();

        // Ініціалізуємо запит. Включаємо Specification, тому що розміри зберігаються там
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Specification) 
            .AsQueryable();

        // Фильтр 1: Поиск по ключевому слову
        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(p => p.Name.Contains(searchString) || p.Brand.Contains(searchString));
        }

        // Фільтр 2: Фільтрування за категорією
        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        // Фільтр 3: Обмеження за мінімальною ціною
        if (minPrice.HasValue)
        {
            query = query.Where(p => p.Price >= minPrice.Value);
        }

        // Фільтр 4: Обмеження за максимальною ціною
        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= maxPrice.Value);
        }

        // ІНЖЕНЕРНА НАДБУДІВКА: Фільтрація за розмірами рами (S, M, L, XL)
        if (frameSizes != null && frameSizes.Length > 0)
        {
            // Фільтруємо продукти, у яких розмір рами в специфікації збігається з вибраними на фронтенді
            query = query.Where(p => p.Specification != null && frameSizes.Contains(p.Specification.FrameSize));
        }

        // Виконуємо скомпільований SQL-запит
        var products = await query.ToListAsync();

        return View(products);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Specification)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        var productReviews = await _context.Reviews
            .Include(r => r.User)
            .Where(r => r.ProductId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        ViewBag.Reviews = productReviews;

        return View(product);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int productId, int rating, string commentText)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(commentText) || userIdString == null)
        {
            return RedirectToAction(nameof(Details), new { id = productId });
        }

        int currentUserId = int.Parse(userIdString);

        var newReview = new Review
        {
            ProductId = productId,
            UserId = currentUserId,
            Rating = rating,
            CommentText = commentText,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(newReview);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = productId });
    }

    // ==========================================
    // НОВИЙ МОДУЛЬ: ІНФОРМАЦІЙНИЙ СЕКТОР (FAQ)
    // ==========================================
    [HttpGet]
    public IActionResult Faq()
    {
        return View();
    }

    public IActionResult Route()
    {
    return View();
    }
    
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}