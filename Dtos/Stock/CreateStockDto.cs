using System.ComponentModel.DataAnnotations;

namespace StockMarket_SocialMediaPlatform.Dtos.Stock
{
    public class CreateStockDto
    {

        [Required]
        [MaxLength(5, ErrorMessage = "Symbol Can't be over than 5 Characters!")]
        public string Symbol { get; set; } = string.Empty;

        [Required]
        [MaxLength(20, ErrorMessage = "CompanyName Can't be over than 20 Characters!")]
        public string CompanyName { get; set; } = string.Empty;

        public decimal Purchase { get; set; }

        public decimal LastDiv { get; set; }

        [Required]
        [MaxLength(20, ErrorMessage = "Industry Can't be over than 20 Characters!")]
        public string Industry { get; set; } = string.Empty;

        public long MarketCap { get; set; }
    }
}
