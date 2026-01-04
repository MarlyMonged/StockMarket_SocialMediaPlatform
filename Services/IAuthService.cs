using StockMarket_SocialMediaPlatform.Dtos;
using StockMarket_SocialMediaPlatform.Dtos.Account;
using StockMarket_SocialMediaPlatform.Models;

namespace StockMarket_SocialMediaPlatform.Services
{
    public interface IAuthService
    {
        Task<AuthModel> Register(RegisterDto dto);
        Task<AuthModel> Login(LoginDto dto);
        Task<string> AddRole(AddRole model);
    }
}
