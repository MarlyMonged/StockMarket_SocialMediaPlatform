using AutoMapper;
using Microsoft.AspNetCore.Identity;
using StockMarket_SocialMediaPlatform.Dtos;
using StockMarket_SocialMediaPlatform.Dtos.Account;
using StockMarket_SocialMediaPlatform.Models;

namespace StockMarket_SocialMediaPlatform.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;
        private readonly IJwtService _jwtSrvice;

        public AuthService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IMapper mapper, IJwtService jwtSrvice)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
            _jwtSrvice = jwtSrvice;
        }

        public async Task<string> AddRole(AddRole model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user is null || !await _roleManager.RoleExistsAsync(model.Role))
                return "Invalid User Id or Role!";

            if (await _userManager.IsInRoleAsync(user, model.Role))
                return "User is already assigned to this role!";

            var result = await _userManager.AddToRoleAsync(user, model.Role);

            if (!result.Succeeded)
                return "Something Wrong!";

            return string.Empty;
        }

        public async Task<AuthModel> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                return new AuthModel { Message = "Invalid Email or Password!" };

            var token = await _jwtSrvice.GenerateToken(user);
            var roles = await _userManager.GetRolesAsync(user);

            return new AuthModel
            {
                IsAuthenticated = true,
                Email = user.Email!,
                UserName = user.UserName!,
                Token = token,
                Roles = roles
            };
        }

        public async Task<AuthModel> Register(RegisterDto dto)
        {
            if (await _userManager.FindByEmailAsync(dto.Email) is not null)
                return new AuthModel { Message = "Email is already registered!" };

            if (await _userManager.FindByNameAsync(dto.Username) is not null)
                return new AuthModel { Message = "Username is already registered!" };

            var user = _mapper.Map<ApplicationUser>(dto);

            var result = await _userManager.CreateAsync(user,dto.Password);

            if(!result.Succeeded)
            {
                var errors = string.Empty;

                foreach(var error in result.Errors)
                {
                    errors += $"{error.Description},";
                }

                return new AuthModel { Message = errors };
            }

            await _userManager.AddToRoleAsync(user, "User");
            var token = await _jwtSrvice.GenerateToken(user);

            return new AuthModel
            {
                UserName = user.UserName!,
                Email = user.Email!,
                IsAuthenticated = true,
                Roles = new List<string> { "User"},
                Token = token
            };
           

        }
    }
}
