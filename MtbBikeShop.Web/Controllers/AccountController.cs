using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting; 
using System.IO; 
using MtbBikeShop.Data;
using MtbBikeShop.Data.Entities;
using MtbBikeShop.Web.Models;

namespace MtbBikeShop.Web.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public AccountController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _webHostEnvironment = webHostEnvironment;
    }

    // ==========================================
    // Авторизація
    // ==========================================

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string login, string password, string? returnUrl = null)
    {
        var hashedPassword = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password)));

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Login == login && u.PasswordHash == hashedPassword);

        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Невірний логін або пароль.");
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Login),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var claimsIdentity = new ClaimsIdentity(claims, "Cookies");
        await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(claimsIdentity));

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    // ==========================================
    // Регістрація
    // ==========================================

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string login, string password, string confirmPassword)
    {
        if (password != confirmPassword)
        {
            ModelState.AddModelError(string.Empty, "Паролі не збігаються.");
            return View();
        }

        var userExists = await _context.Users.AnyAsync(u => u.Login == login);
        if (userExists)
        {
            ModelState.AddModelError(string.Empty, "Користувач з таким логіном вже існує.");
            return View();
        }

        var hashedPassword = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password)));

        var newUser = new User
        {
            Login = login,
            PasswordHash = hashedPassword,
            Role = "User"
        };

        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, newUser.Login),
            new Claim(ClaimTypes.NameIdentifier, newUser.Id.ToString()),
            new Claim(ClaimTypes.Role, newUser.Role)
        };

        var claimsIdentity = new ClaimsIdentity(claims, "Cookies");
        await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(claimsIdentity));

        return RedirectToAction("Index", "Home");
    }

    // ==========================================
    // Персональний кабінет
    // ==========================================

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return RedirectToAction("Login");
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
        {
            return RedirectToAction("Logout");
        }

        
        var userOrders = await _context.Orders
            .Where(o => o.UserId == userIdClaim) 
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        var viewModel = new ProfileViewModel
        {
            Login = user.Login,
            Role = user.Role,
            Orders = userOrders,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            AvatarPath = user.AvatarPath
        };

        return View(viewModel);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> EditProfile()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId)) return RedirectToAction("Login");

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) return RedirectToAction("Logout");

        var model = new EditProfileViewModel
        {
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            CurrentAvatarPath = user.AvatarPath
        };

        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(EditProfileViewModel model)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId)) return RedirectToAction("Login");

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) return RedirectToAction("Logout");

        user.FullName = model.FullName;
        user.PhoneNumber = model.PhoneNumber;

        if (model.AvatarFile != null && model.AvatarFile.Length > 0)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "avatars");
            
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.AvatarFile.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await model.AvatarFile.CopyToAsync(fileStream);
            }

            user.AvatarPath = "/images/avatars/" + uniqueFileName;
        }

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        return RedirectToAction("Profile");
    }

    // ==========================================
    // Вихід з аккаунта
    // ==========================================

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("Cookies");
        return RedirectToAction("Index", "Home");
    }

    // ==========================================
    // Сектор безпеки 
    // ==========================================

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}