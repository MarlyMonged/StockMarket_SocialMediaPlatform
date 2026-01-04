using System.ComponentModel.DataAnnotations;

namespace StockMarket_SocialMediaPlatform.Dtos
{
    public class LoginDto
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
