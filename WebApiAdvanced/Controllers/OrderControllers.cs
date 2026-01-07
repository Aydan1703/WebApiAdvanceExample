using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiAdvanced.DAL.EfCore;
using WebApiAdvanced.Entities;
using WebApiAdvanced.Entities.DTOs.CategoryDTOs;
using WebApiAdvanced.Entities.DTOs.OrderDTOs;

namespace WebApiAdvanced.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderControllers : ControllerBase
    {
        private readonly WebApiAdvancedDbContext _context;
        IMapper _mapper;
        public OrderControllers(WebApiAdvancedDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<List<GetOrderDto>>> GetAll()
        {

            var orders = await _context.Orders.ToListAsync();
            return Ok(_mapper.Map<GetCategoryDto>(orders));
        }
        [HttpPost]
        public async Task<ActionResult<GetOrderDto>> Create(UpdatedOrderDto dto)
        {
            Order order = _mapper.Map<Order>(dto);
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            var result = _mapper.Map<GetOrderDto>(order);
            //Category category = new Category
            //{
            //    Id = Guid.NewGuid(),
            //    CreatedAt = DateTime.UtcNow,
            //    Name = dto.Name,
            //    Description = dto.Description,

            //};            
            return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdatedOrderDto dto)
        {
            Order order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);
            if (order == null) { return NotFound(); }
            _mapper.Map(dto, order);
            //category.Name = category.Name == null ? category.Name = dto.Name : category.Name;
            //category.Description = category.Description == null ? category.Description = dto.Description : category.Description;
            order.UpdatedAt = DateTime.UtcNow;
            //_context.Update(category);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<GetOrderDto>> GetOrderById(Guid id)
        {
            Order order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);
            if (order == null) { return NotFound(); }
            //GetCategoryDto dto = new GetCategoryDto()
            //{
            //    Name = category.Name,
            //    Description = category.Description,
            //};
            return Ok(_mapper.Map<GetOrderDto>(order));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            _context.Remove(order);
            await _context.SaveChangesAsync();//await hemise savechangesde yazilir ya nece?
            return Ok();
        }

    }
}
