using System.ComponentModel.DataAnnotations;

namespace MtbBikeShop.Data.Entities;

public class User
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Login { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty; 

    [Required]
    [StringLength(20)]
    public string Role { get; set; } = "User"; 
    [StringLength(100)]
    public string? FullName { get; set; } 

    [StringLength(20)]
    public string? PhoneNumber { get; set; } 

    public string? AvatarPath { get; set; } 
}