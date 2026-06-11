using Microsoft.AspNetCore.Http;

namespace MtbBikeShop.Web.Models;

public class EditProfileViewModel
{
    public string? FullName { get; set; }
    
    public string? PhoneNumber { get; set; }
    
    public IFormFile? AvatarFile { get; set; }
    
    public string? CurrentAvatarPath { get; set; }
}