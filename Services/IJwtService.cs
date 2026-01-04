using StockMarket_SocialMediaPlatform.Models;

namespace StockMarket_SocialMediaPlatform.Services
{
    public interface IJwtService
    {
        Task<string> GenerateToken(ApplicationUser user);
    }
}
