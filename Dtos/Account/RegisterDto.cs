using System.ComponentModel.DataAnnotations;

namespace StockMarket_SocialMediaPlatform.Dtos.Account
{
    public class RegisterDto
    {
        [Required, MaxLength(100)]
        public string FirstName { get; set; }

        [Required, MaxLength(100)]
        public string LastName { get; set; }

        [Required, MaxLength(100)]
        public string Username { get; set; }

        [Required, MaxLength(100)]
        public string Email { get; set; }

        [Required, MaxLength(100)]
        public string Password { get; set; }
    }
}
