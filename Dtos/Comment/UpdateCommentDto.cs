using System.ComponentModel.DataAnnotations;

namespace StockMarket_SocialMediaPlatform.Dtos.Comment
{
    public class UpdateCommentDto
    {

        [Required]
        [MaxLength(50, ErrorMessage = "Content Can't be over than 20 Characters!")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(50, ErrorMessage = "Content Can't be over than 20 Characters!")]
        public string Content { get; set; } = string.Empty;

     
    }
}
