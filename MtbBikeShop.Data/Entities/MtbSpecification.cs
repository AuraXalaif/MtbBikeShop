namespace MtbBikeShop.Data.Entities;

public class MtbSpecification
{
    public int Id { get; set; }

    // --- ОБЩИЕ ХАРАКТЕРИСТИКИ ---
    public string BikeType { get; set; } = string.Empty;       // Тип велосипеда (Гірські (MTB) / Sport)
    public int ModelYear { get; set; }                          // Модельний рік (2026)
    public double MaxLoadKg { get; set; }                      // Максимальне навантаження (135 кг)

    // --- РАМА И АМОРТИЗАЦИЯ ---
    public string FrameMaterial { get; set; } = string.Empty;  // Матеріал рами (Алюміній TFS V)
    public string FrameSize { get; set; } = string.Empty;      // Розмір рами (S, M, L, XL)
    public string SuspensionType { get; set; } = string.Empty; // Тип амортизації (Hardtail / Air)
    public string Fork { get; set; } = string.Empty;            // Модель вилки (SR Suntour XCR32 Boost LOR)
    public int ForkTravelMm { get; set; }                      // Хід вилки (120 мм)

    // --- ТРАНСМИССИЯ И ПРИВОД ---
    public string Drivetrain { get; set; } = string.Empty;     // Механічна / Модель (Shimano CUES U6000)
    public int SpeedsCount { get; set; }                        // Кількість швидкостей (10 (1x10))
    public string RearDerailleur { get; set; } = string.Empty;  // Задній перемикач (Shimano CUES U6000 GS)
    public string Shifters { get; set; } = string.Empty;        // Ручки перемикання (Shimano CUES U6000)

    // --- ТОРМОЗНАЯ СИСТЕМА ---
    public string Brakes { get; set; } = string.Empty;         // Гальма (Дискові гідравлічні Shimano MT200)
    public string BrakeRotors { get; set; } = string.Empty;    // Ротори (Shimano RT10 180mm / 160mm)

    // --- КОЛЕСА ---
    public double WheelSize { get; set; }                     // Розмір коліс (29)
    public string Tires { get; set; } = string.Empty;           // Шини (Kenda Booster 29x2.4")
}