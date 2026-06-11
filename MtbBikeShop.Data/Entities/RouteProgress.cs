using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace MtbBikeShop.Data.Entities
{
    [Index(nameof(UserId), IsUnique = true)]
    public class RouteProgress
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty; 

        [ForeignKey(nameof(UserId))]
        public virtual IdentityUser? User { get; set; } 
        
        [Range(0, 9)]
        public int CurrentNode { get; set; } = 0; 
        
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}