using MtbBikeShop.Data.Entities;

namespace MtbBikeShop.Web.Models;

public class ProfileViewModel
{
    public string Login { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? AvatarPath { get; set; }

    public List<Order> Orders { get; set; } = new();
}