using MtbBikeShop.Data;
using MtbBikeShop.Data.Entities;
using System.Security.Cryptography;
using System.Text;

namespace MtbBikeShop.Web;

public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        // 0. Инициализация системных пользователей
        if (!context.Users.Any())
        {
            context.Users.AddRange(
                new User 
                { 
                    Login = "rider", 
                    PasswordHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes("user123"))), 
                    Role = "User" 
                },
                new User 
                { 
                    Login = "supervisor", 
                    PasswordHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes("admin123"))), 
                    Role = "Supervisor" 
                }
            );
            context.SaveChanges();
        }

        // Защита от дублирования данных
        if (context.Products.Any() || context.Categories.Any()) 
        {
            return;
        }

        // 1. Создание базовых категорий
        var mtbCategory = new Category { Name = "Гірські (MTB)" };
        var eBikeCategory = new Category { Name = "Електровелосипеди" };
        var cityCategory = new Category { Name = "Міські та Гравійні" };
        
        context.Categories.AddRange(mtbCategory, eBikeCategory, cityCategory);
        context.SaveChanges();

        // 2. Генерация премиального сегмента
        var ktmSpec = new MtbSpecification
        {
            BikeType = "Ендуро / Електро (E-Bike)", ModelYear = 2026, MaxLoadKg = 140,
            FrameMaterial = "Carbon / Alloy rear", FrameSize = "L", SuspensionType = "Full Suspension",
            Fork = "Fox 38 Float Factory 29", ForkTravelMm = 170, Drivetrain = "Електронна (SRAM AXS)",
            SpeedsCount = 12, RearDerailleur = "SRAM GX Eagle AXS", Shifters = "SRAM AXS Pod",
            Brakes = "Magura MT7 4-piston", BrakeRotors = "203mm / 203mm", WheelSize = 29, Tires = "Maxxis Assegai 2.5\""
        };
        
        var cannondaleSpec = new MtbSpecification
        {
            BikeType = "Cross-Country / Двопідвіс", ModelYear = 2025, MaxLoadKg = 130,
            FrameMaterial = "Carbon (Scalpel Series)", FrameSize = "M", SuspensionType = "Full Suspension",
            Fork = "Lefty Ocho Carbon", ForkTravelMm = 120, Drivetrain = "Механічна Shimano XTR",
            SpeedsCount = 12, RearDerailleur = "Shimano XTR M9100", Shifters = "Shimano XTR",
            Brakes = "Shimano XTR M9120", BrakeRotors = "180mm / 160mm", WheelSize = 29, Tires = "Schwalbe Racing Ralph 2.25\""
        };
        
        var mondrakerSpec = new MtbSpecification
        {
            BikeType = "Forward Geometry Trail", ModelYear = 2026, MaxLoadKg = 135,
            FrameMaterial = "Stealth Air Full Carbon", FrameSize = "XL", SuspensionType = "Full Suspension",
            Fork = "Fox 36 Float GRIP2", ForkTravelMm = 160, Drivetrain = "Shimano XT",
            SpeedsCount = 12, RearDerailleur = "Shimano XT M8100", Shifters = "Shimano XT",
            Brakes = "Sram Code R", BrakeRotors = "200mm / 200mm", WheelSize = 29, Tires = "Maxxis Minion DHF"
        };

        var premiumProducts = new List<Product>
        {
            new Product { Name = "Scalpel Carbon 4", Brand = "Cannondale", Price = 118000.00m, CategoryId = mtbCategory.Id, Specification = cannondaleSpec, ImageUrl = "/images/1.jpg" },
            new Product { Name = "Crafty Carbon RR", Brand = "Mondraker", Price = 289000.00m, CategoryId = eBikeCategory.Id, Specification = mondrakerSpec, ImageUrl = "/images/2.jpg" },
            new Product { Name = "Macina Prowler Prestige", Brand = "KTM", Price = 451500.00m, CategoryId = eBikeCategory.Id, Specification = ktmSpec, ImageUrl = "/images/3.jpg" }
        };
        context.Products.AddRange(premiumProducts);
        // SaveChanges для премиум сегмента можно отложить до финального пакета, но оставим здесь для строгости ID

        // 3. Автоматизированная генерация массового сегмента
        // Очищенный массив (без KTM, Cannondale, Mondraker)
        var massBrands = new string[]
        {
            "Merida", "Giant", "Cyclone", "Orbea", "Marin", "Winner", 
            "Pride", "Scott", "Kinetic", "Norco", "Kona", "GT", 
            "Bianchi", "Leon", "Dorozhnik", "Apollo", "Liv", "Momentum", 
            "RoyalBaby", "Aventon", "Factor"
        };

        var basePrice = 14500.00m;
        int imageCounter = 4; // Начинаем распределение с файла 4.jpg
        var genericProductsBatch = new List<Product>();

        foreach (var brand in massBrands)
        {
            var genericSpec = new MtbSpecification
            {
                BikeType = "Гірський / Прогулянковий",
                ModelYear = 2025,
                MaxLoadKg = 120,
                FrameMaterial = "Алюмінієвий сплав (Alloy 6061)",
                FrameSize = "L",
                SuspensionType = "Hardtail (Амортизаційна вилка)",
                Fork = "SR Suntour XCE / XCM",
                ForkTravelMm = 100,
                Drivetrain = "Трансмісія Shimano Tourney / Altus",
                SpeedsCount = 21,
                RearDerailleur = "Shimano Altus",
                Shifters = "Shimano ST-EF500",
                Brakes = "Дискові механічні / Гідравліка",
                BrakeRotors = "160мм / 160мм",
                WheelSize = 29,
                Tires = "MTB Kenda / CST 29x2.1\""
            };

            int catId = mtbCategory.Id;
            if (brand == "Dorozhnik" || brand == "RoyalBaby" || brand == "Momentum") catId = cityCategory.Id;
            if (brand == "Aventon") catId = eBikeCategory.Id;

            // Защита: если счетчик превысит 24, используем placeholder
            string currentImage = imageCounter <= 24 ? $"/images/{imageCounter}.jpg" : "/images/placeholder.jpg";

            var product = new Product
            {
                Name = $"{brand} Trail Comp 29\"",
                Brand = brand,
                Price = basePrice + (brand.Length * 2300m),
                CategoryId = catId,
                Specification = genericSpec, // Привязка объекта напрямую, без ID
                ImageUrl = currentImage
            };
            
            genericProductsBatch.Add(product);
            imageCounter++;
        }

        // Финальный коммит всех сгенерированных данных одним пакетом
        context.Products.AddRange(genericProductsBatch);
        context.SaveChanges();
    }
}