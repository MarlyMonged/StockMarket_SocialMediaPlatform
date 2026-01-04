using StockMarket_SocialMediaPlatform.Dtos.Comment;
using StockMarket_SocialMediaPlatform.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockMarket_SocialMediaPlatform.Dtos.Stock
{
    public class StockDto
    {
        public int Id { get; set; }

        public string Symbol { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;

        public decimal Purchase { get; set; }

        public decimal LastDiv { get; set; }

        public string Industry { get; set; } = string.Empty;

        public long MarketCap { get; set; }

        public ICollection<CommentDto> Comments { get; set; }
    }
}
