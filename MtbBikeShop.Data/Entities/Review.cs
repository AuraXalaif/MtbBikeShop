using System.ComponentModel.DataAnnotations;

namespace MtbBikeShop.Data.Entities;

public class Review
{
    public int Id { get; set; }

    [Required]
    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Required]
    public int UserId { get; set; } 
    public User? User { get; set; }

    [Required]
    [Range(1, 5, ErrorMessage = "Оцінка має бути від 1 до 5 зірок.")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Поле коментаря не може бути порожнім.")]
    [StringLength(1000, ErrorMessage = "Коментар не може перевищувати 1000 символів.")]
    public string CommentText { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}