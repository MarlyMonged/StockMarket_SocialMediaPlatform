using AutoMapper;
using StockMarket_SocialMediaPlatform.Dtos.Account;
using StockMarket_SocialMediaPlatform.Dtos.Comment;
using StockMarket_SocialMediaPlatform.Dtos.Stock;
using StockMarket_SocialMediaPlatform.Models;

namespace StockMarket_SocialMediaPlatform
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            CreateMap<Stock,StockDto>();
            CreateMap<CreateStockDto,Stock>();
            CreateMap<UpdateStockDto,Stock>();
            CreateMap<Comment, CommentDto>();
            CreateMap<CreateCommentDto, Comment>();
            CreateMap<UpdateCommentDto, Comment>();
            CreateMap<RegisterDto, ApplicationUser>();
        }
    }
}
