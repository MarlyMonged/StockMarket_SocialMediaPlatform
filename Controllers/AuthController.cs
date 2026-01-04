using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StockMarket_SocialMediaPlatform.Dtos;
using StockMarket_SocialMediaPlatform.Dtos.Account;
using StockMarket_SocialMediaPlatform.Models;
using StockMarket_SocialMediaPlatform.Services;

namespace StockMarket_SocialMediaPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController( IAuthService authService)
        {
           
            _authService = authService;
        }
        [HttpPost("Register")]
        public async Task<IActionResult>Register([FromBody]RegisterDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _authService.Register(dto);

            if (!result.IsAuthenticated) return BadRequest(result.Message);

            return Ok(result);

        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody]LoginDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _authService.Login(dto);

            if (!result.IsAuthenticated) return BadRequest(result.Message);

            return Ok(result);

        }

        [Authorize(Roles ="Admin")]
        [HttpPost("AddRole")]
        public async Task<IActionResult> AddRole([FromBody] AddRole model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _authService.AddRole(model);

            if (!string.IsNullOrEmpty(result)) return BadRequest(result);


            return Ok(result);

        }
    }
}
