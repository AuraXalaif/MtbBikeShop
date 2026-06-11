using Microsoft.EntityFrameworkCore;
using MtbBikeShop.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Реєстрація контексту бази даних за допомогою рядка підключення з appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =========================================================================
// КРИТИЧНИЙ БЛОК: Реєстрація служб автентифікації (Cookie Authentication)
// =========================================================================
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "Cookies";
    options.DefaultChallengeScheme = "Cookies";
})
.AddCookie("Cookies", options =>
{
    // Указываем системе, куда перенаправлять пользователя для входа в систему
    options.LoginPath = "/Account/Login"; 
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// =========================================================================
// ІНТЕГРАЦІЯ SIGNALR: Реєстрація служби для WebSockets
// =========================================================================
builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// =========================================================================
// СТРОГИЙ ПОРЯДОК КОНВЕЙЕРА (MIDDLEWARE):
// Сначала проверяем КТО зашел (Authentication), затем — ЧТО ему можно (Authorization)
// =========================================================================
app.UseAuthentication(); 
app.UseAuthorization();
// =========================================================================

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// =========================================================================
// ІНТЕГРАЦІЯ SIGNALR: Маршрут для підключення клієнтів до Хабу
// =========================================================================
app.MapHub<MtbBikeShop.Web.Hubs.OrderHub>("/orderHub");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    MtbBikeShop.Web.DbInitializer.Seed(context);
}

app.Run();