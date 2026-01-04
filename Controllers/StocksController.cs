using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockMarket_SocialMediaPlatform.Data;
using StockMarket_SocialMediaPlatform.Dtos.Stock;
using StockMarket_SocialMediaPlatform.Interfaces;
using StockMarket_SocialMediaPlatform.Models;

namespace StockMarket_SocialMediaPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StocksController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public StocksController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet("GetAllStocks")]
        public async Task<IActionResult> GetAllStocks()
        {
            var stocks = await _unitOfWork.Stocks.GetAllAsync();

            var dto = _mapper.Map<IEnumerable<StockDto>>(stocks);


            return Ok(dto);
        }

        [HttpGet("GetAllStocksWithComments")]
        public async Task<IActionResult> GetAllStocksWithComments()
        {
            var stocks = await _unitOfWork.Stocks.GetAllStocksWithCommentsAsync();

            var dto = _mapper.Map<IEnumerable<StockDto>>(stocks);


            return Ok(dto);
        }


        [HttpGet("GetStockById/{id:int}")]
        public async Task<IActionResult>GetStockById(int id)
        {
            var stock = await _unitOfWork.Stocks.GetByIdAsync(id);

            if (stock == null)
                return NotFound($"Stock with id {id} is not found!");
            
            var dto = _mapper.Map<StockDto>(stock);


            return Ok(dto);
            
        }

        [HttpGet("GetStockByIdWithComments/{id:int}")]
        public async Task<IActionResult> GetStockByIdWithComments(int id)
        {
            var stock = await _unitOfWork.Stocks.GetStockByIdWithCommentsAsync(id);

            if (stock == null)
                return NotFound($"Stock with id {id} is not found!");

            var dto = _mapper.Map<StockDto>(stock);


            return Ok(dto);

        }
        [HttpGet("GetByName/{name:alpha}")]
        public async Task<IActionResult>GetByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("string must be provided! ");

            var stock = await _unitOfWork.Stocks.Search(x => x.Symbol.ToLower() == name, c => c.Comments);

            if (stock == null)
                return NotFound($"Stock with Name {name} is not found!");

            var dto = _mapper.Map<StockDto>(stock);
            return Ok(dto);

        }

        [HttpPost("CreateStock")]
        public async Task<IActionResult> CreateStock([FromBody]CreateStockDto createStockDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var stock =  _mapper.Map<Stock>(createStockDto);

            await _unitOfWork.Stocks.CreateAsync(stock);
            await _unitOfWork.Save();

            return CreatedAtAction(nameof(GetStockById), new { id = stock.Id }, createStockDto);
        }
        [HttpPut("UpdateStock/{id:int}")]
        public async Task<IActionResult> UpdateStock([FromRoute] int id, [FromBody] UpdateStockDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var stock = await _unitOfWork.Stocks.GetByIdAsync(id);

            if (stock is null)
                return NotFound($"Stock with id {id} is not found!");

            _mapper.Map(dto,stock);

            await _unitOfWork.Stocks.UpdateAsync(stock);
            await _unitOfWork.Save();

            return Ok(dto);
        }
        [HttpDelete("DeleteStock/{id:int}")]
        public async Task<IActionResult> DeleteStock([FromRoute] int id)
        {
            var stock = await _unitOfWork.Stocks.GetByIdAsync(id);

            if (stock is null)
                return NotFound($"Stock with id {id} is not found!");

            await _unitOfWork.Stocks.DeleteAsync(id);
            await _unitOfWork.Save();

            return NoContent();
        }
    }
}
