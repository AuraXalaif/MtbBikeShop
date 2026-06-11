using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using MtbBikeShop.Data;
using MtbBikeShop.Data.Entities;
using MtbBikeShop.Web.Models;
using MtbBikeShop.Web.Hubs;

namespace MtbBikeShop.Web.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly AppDbContext _context;
    private readonly IHubContext<OrderHub> _hubContext;

    public CartController(AppDbContext context, IHubContext<OrderHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    public async Task<IActionResult> Index()
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        var cartItems = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userIdString)
            .ToListAsync();

        return View(cartItems);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdString == null) return Challenge();

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userIdString && c.ProductId == productId);

        if (existingItem != null)
        {
            existingItem.Quantity++;
        }
        else
        {
            var newItem = new CartItem
            {
                UserId = userIdString,
                ProductId = productId,
                Quantity = 1
            };
            _context.CartItems.Add(newItem);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFromCart(int id)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdString == null) return Challenge();

        var item = await _context.CartItems
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userIdString);

        if (item != null)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdString == null) return Challenge();

        var hasItems = await _context.CartItems.AnyAsync(c => c.UserId == userIdString);
        if (!hasItems)
        {
            return RedirectToAction(nameof(Index));
        }

        return View(new CheckoutViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdString == null) return Challenge();

        var userCartItems = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userIdString)
            .ToListAsync();

        if (!userCartItems.Any())
        {
            return RedirectToAction(nameof(Index));
        }

        decimal totalOrderPrice = userCartItems.Sum(item => (item.Product?.Price ?? 0) * item.Quantity);

        var order = new Order
        {
            UserId = userIdString,
            CustomerName = model.CustomerName,
            Phone = model.Phone,
            DeliveryAddress = model.DeliveryAddress,
            TotalPrice = totalOrderPrice,
            OrderDate = DateTime.Now
        };

        foreach (var cartItem in userCartItems)
        {
            var orderItem = new OrderItem
            {
                ProductId = cartItem.ProductId,
                Quantity = cartItem.Quantity,
                Price = cartItem.Product?.Price ?? 0 
            };
            order.OrderItems.Add(orderItem);
        }

        _context.Orders.Add(order);
        _context.CartItems.RemoveRange(userCartItems);

        await _context.SaveChangesAsync();

        // --- ТРІГГЕР SIGNALR З МОДУЛЕМ "ВИСОКОЇ ГОТОВНОСТІ" ---
        // Якщо замовлення > 20,000, адмін отримує сигнал тривоги
        bool isUrgent = order.TotalPrice > 20000;

        await _hubContext.Clients.All.SendAsync("ReceiveNewOrder", new
        {
            id = order.Id,
            date = order.OrderDate.ToString("dd.MM.yyyy HH:mm"),
            client = order.CustomerName,
            phone = order.Phone,
            total = order.TotalPrice.ToString("N2") + " ₴",
            status = "New",
            isUrgent = isUrgent // Маркер для фронтенда
        });

        return RedirectToAction(nameof(OrderSuccess));
    }

    [HttpGet]
    public IActionResult OrderSuccess()
    {
        return View();
    }
}