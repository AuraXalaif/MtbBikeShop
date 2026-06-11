using System.ComponentModel.DataAnnotations;

namespace MtbBikeShop.Data.Entities;

public class ForumTopic
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва теми є обов'язковою.")]
    [StringLength(150, ErrorMessage = "Назва теми не може перевищувати 150 символів.")]
    public string Title { get; set; } = null!;

    [Required]
    public int UserId { get; set; } 
    public User? User { get; set; } // Автор, который создал тему

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Связь "один ко многим": в одной теме может быть много ответов
    public ICollection<ForumPost> Posts { get; set; } = new List<ForumPost>();
}