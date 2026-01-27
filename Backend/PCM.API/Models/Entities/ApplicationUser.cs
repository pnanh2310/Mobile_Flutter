using Microsoft.AspNetCore.Identity;

namespace PCM.API.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? LastLogin { get; set; }
        public bool IsActive { get; set; } = true;
        
        // Navigation property
        public virtual _123_Members? Member { get; set; }
    }
}