using System.ComponentModel.DataAnnotations;

namespace MtbBikeShop.Data.Entities;

public class ForumPost
{
    public int Id { get; set; }

    [Required]
    public int ForumTopicId { get; set; }
    public ForumTopic? ForumTopic { get; set; } 

    [Required]
    public int UserId { get; set; } 
    public User? User { get; set; } 

    [Required(ErrorMessage = "Текст повідомлення не може бути порожнім.")]
    [StringLength(2000, ErrorMessage = "Повідомлення не може перевищувати 2000 символів.")]
    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}