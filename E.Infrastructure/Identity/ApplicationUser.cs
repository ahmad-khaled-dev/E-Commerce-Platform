




using Microsoft.AspNetCore.Identity;

namespace E.Infrastructure.Identity
{
    public class ApplicationUser   :IdentityUser<int>
    {
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
