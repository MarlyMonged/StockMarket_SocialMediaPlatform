using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StockMarket_SocialMediaPlatform.Dtos.Comment;
using StockMarket_SocialMediaPlatform.Interfaces;
using StockMarket_SocialMediaPlatform.Models;
using System.Xml.Linq;

namespace StockMarket_SocialMediaPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CommentsController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;  
            _mapper = mapper;
        }

        [HttpGet("GetAllComments")]
        public async Task<IActionResult>GetAllComments()
        {
            var Comments = await _unitOfWork.Comments.GetAllAsync();

            var dto = _mapper.Map<IEnumerable<CommentDto>>(Comments);

            return Ok(dto);
        }
        [HttpGet("GetCommentById/{id:int}")]

        public async Task<IActionResult>GetCommentById(int id)
        {
            var comment = await _unitOfWork.Comments.GetByIdAsync(id);

            if (comment == null) return NotFound($"Comment with id {id} is not found!");

            var dto = _mapper.Map<CommentDto>(comment);

            return Ok(dto);
           
        }
        [HttpGet("GetCommentByStockId/{id:int}")]
        public async Task<IActionResult>GetCommentByStockId(int id)
        {

            if (!await _unitOfWork.Stocks.IsExistingStock(id))
                return BadRequest("Invalid Stock Id!");

            var comments = await _unitOfWork.Comments.GetCommentsByStockId(id);


            var dto = _mapper.Map<IEnumerable<CommentDto>>(comments);


            return Ok(dto);

        }
        [HttpPost("CreateComment")]
        public async Task<IActionResult> CreateComment([FromBody] CreateCommentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _unitOfWork.Stocks.IsExistingStock(dto.StockId))
                return BadRequest("Invalid Stock Id!");
            
            var comment = _mapper.Map<Comment>(dto);

            await _unitOfWork.Comments.CreateAsync(comment);

            await _unitOfWork.Save();

            return Ok(dto);

               
        }
        [HttpPut("UpdateComment/{id:int}")]
        public async Task<IActionResult> UpdateComment([FromRoute] int id, [FromBody] UpdateCommentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var comment = await _unitOfWork.Comments.GetByIdAsync(id);

            if (comment == null) return NotFound($"Comment With id {id} is not found!");

            _mapper.Map(dto, comment);

            await _unitOfWork.Comments.UpdateAsync(comment);
            await _unitOfWork.Save();

            return Ok(dto); 
        }
        [HttpDelete("DeleteComment/{id:int}")]
        public async Task<IActionResult> DeleteComment([FromRoute] int id)
        {
            var comment = await _unitOfWork.Comments.GetByIdAsync(id);

            if (comment == null) return NotFound($"Comment With id {id} is not found!");

            await _unitOfWork.Comments.DeleteAsync(id);
            await _unitOfWork.Save();

            return NoContent();
        }
    }
}
