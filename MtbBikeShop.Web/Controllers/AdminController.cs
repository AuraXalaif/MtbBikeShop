using System;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MtbBikeShop.Data;
using MtbBikeShop.Data.Entities;

namespace MtbBikeShop.Web.Controllers;

[Authorize(Roles = "Supervisor")]
public class AdminController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _webHostEnvironment;

    // Ін'єкція залежності IWebHostEnvironment для доступу до папки wwwroot
    public AdminController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _webHostEnvironment = webHostEnvironment;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Specification)
            .ToListAsync();
        return View(products);
    }

    [HttpGet]
    public async Task<IActionResult> Orders()
    {
        var orders = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
            
        return View(orders);
    }

    // ==========================================================
    // Керування статусами замовлень с автоматичним повідомленням
    // ==========================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null) return NotFound();

        order.Status = status;

        // ЛОГИКА АВТОМАТИЧНОГО ВІДМОВЛЕННЯ
        if (status == OrderStatus.Cancelled)
        {
            order.AdminNote = "На жаль, маємо відсутність моделі в даний момент.";
        }
        else
        {
            order.AdminNote = null;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Orders));
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Categories = _context.Categories.ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product, MtbSpecification specification)
    {
        if (ModelState.IsValid)
        {
            // 1. Спочатку зберігаємо специфікацію, щоб отримати її ID
            _context.MtbSpecifications.Add(specification);
            await _context.SaveChangesAsync();
            product.SpecificationId = specification.Id;

            // 2. Обробляємо прикріплений медіафайл, якщо він існує
            if (product.ImageFile != null)
            {
                
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
                
                
                Directory.CreateDirectory(uploadsFolder);
                
                
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + product.ImageFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                
                
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await product.ImageFile.CopyToAsync(fileStream);
                }
                
                
                product.ImageUrl = "/images/products/" + uniqueFileName;
            }

            // 3. Сохраняем продукт со всеми связями
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        
        ViewBag.Categories = _context.Categories.ToList();
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products
            .Include(p => p.Specification)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product != null)
        {
            

            if (product.Specification != null)
            {
                _context.MtbSpecifications.Remove(product.Specification);
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}