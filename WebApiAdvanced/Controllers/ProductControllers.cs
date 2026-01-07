using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiAdvanced.DAL.EfCore;
using WebApiAdvanced.Entities;
using WebApiAdvanced.Entities.DTOs.CategoryDTOs;
using WebApiAdvanced.Entities.DTOs.ProductDTOs;

namespace WebApiAdvanced.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductControllers : ControllerBase
    {
        private readonly WebApiAdvancedDbContext _context;
        IMapper _mapper;
        public ProductControllers(WebApiAdvancedDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<List<GetProductDto>>> GetAll()
        {

            var products = await _context.Products.ToListAsync();
            var result =_mapper.Map<List<GetProductDto>>(products);

            return Ok(_mapper.Map<GetProductDto>(products));
        }
        [HttpPost]
        public async Task<ActionResult<GetProductDto>> Create(CreatedCategoryDto dto)
        {
            Product product = _mapper.Map<Product>(dto);
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            var result = _mapper.Map<GetProductDto>(product);
            //Category category = new Category
            //{
            //    Id = Guid.NewGuid(),
            //    CreatedAt = DateTime.UtcNow,
            //    Name = dto.Name,
            //    Description = dto.Description,

            //};            
            return CreatedAtAction(nameof(GetProductPyId), new { id = product.Id }, result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateProductDto dto)
        {
            Product product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) { return NotFound(); }
            _mapper.Map(dto,product);
            //product.Name = product.Name == null ? product.Name = dto.Name : product.Name;
            //product.Description = product.Description == null ? product.Description = dto.Description : product.Description;
            product.UpdatedAt = DateTime.UtcNow;
            //_context.Update(product);
            await _context.SaveChangesAsync();
            return NoContent();//ACTION ILE YAZILMALIDIRMI???????
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<GetProductDto>> GetProductPyId(Guid id)
        {
            Product product = await _context.Products.FirstOrDefaultAsync(p=> p.Id == id);
            if (product == null) { return NotFound(); }
            //GetCategoryDto dto = new GetCategoryDto()
            //{
            //    Name = category.Name,
            //    Description = category.Description,
            //};
            return Ok(_mapper.Map<GetProductDto>(product));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var product = await _context.Categories.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            _context.Remove(product);
            await _context.SaveChangesAsync();//await hemise savechangesde yazilir ya nece?
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        //BuradA INCLUDE YAZMADAN DA SELECT YAZMAQ OLAR
        {
            var products=await _context.Products.Include("Category").Select(p => new GetProductDto
            {
                Name = p.Name,
                Description = p.Description,
                CategoryName=p.Category.Name,
                Price = p.Price
            }).ToListAsync();
            var result=_mapper.Map<List<GetProductDto>>(products);
            return Ok(result);
        }
    }
}

