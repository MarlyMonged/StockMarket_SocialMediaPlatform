using Microsoft.AspNetCore.Identity;

namespace StockMarket_SocialMediaPlatform.Models
{
    public class ApplicationUser :IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
