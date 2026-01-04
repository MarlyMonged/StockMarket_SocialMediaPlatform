using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockMarket_SocialMediaPlatform.Dtos.Comment
{
    public class CreateCommentDto
    {
        [Required]
        [MaxLength(50,ErrorMessage ="Title Can't be over than 20 Characters!")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(50, ErrorMessage = "Content Can't be over than 20 Characters!")]
        public string Content { get; set; } = string.Empty;

        public int StockId { get; set; }
    }
}
