using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiAdvanced.DAL.EfCore;
using WebApiAdvanced.DAL.Repositories.Abstract;
using WebApiAdvanced.Entities;
using WebApiAdvanced.Entities.DTOs.CategoryDTOs;

namespace WebApiAdvanced.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CategoryControllers : ControllerBase
    {
        //private readonly WebApiAdvancedDbContext _context;
        IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;

        public CategoryControllers(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public CategoryControllers( IMapper mapper)
        {
            
            _mapper = mapper;
        }
        [HttpGet]
        //[Authorize(Roles="Admin")]
        public async Task<ActionResult<List<GetCategoryDto>>> GetAll(int page=1,int size=15)
        {

            var categories = await _categoryRepository.GetPaginatedAsync(page,size);//bu method hardan gelirrrr
            return Ok(_mapper.Map<GetCategoryDto>(categories));
        }
        [HttpPost]
        public async Task<ActionResult<GetCategoryDto>> Create(UpdatedCategoryDto dto)
        {
            Category category=_mapper.Map<Category>(dto);
            await _categoryRepository.AddCategoryAsync(category);
            await _categoryRepository.SaveAsync();
            var result=_mapper.Map<GetCategoryDto>(category);
            //Category category = new Category
            //{
            //    Id = Guid.NewGuid(),
            //    CreatedAt = DateTime.UtcNow,
            //    Name = dto.Name,
            //    Description = dto.Description,

            //};            
            return CreatedAtAction(nameof(GetCategoryById), new { id=category.Id},result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdatedCategoryDto dto)
        {
            Category category = await _categoryRepository.Get(c => c.Id == id);
            if (category == null) { return NotFound(); }
            _mapper.Map(dto, category);
            //category.Name = category.Name == null ? category.Name = dto.Name : category.Name;
            //category.Description = category.Description == null ? category.Description = dto.Description : category.Description;
            category.UpdatedAt = DateTime.UtcNow;
            //_context.Update(category);
            await _categoryRepository.SaveAsync();
            return NoContent();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<GetCategoryDto>> GetCategoryById(Guid id) 
        {
            Category category=await _categoryRepository.Get(c=>c.Id == id);
            if (category == null) { return NotFound(); }
            //GetCategoryDto dto = new GetCategoryDto()
            //{
            //    Name = category.Name,
            //    Description = category.Description,
            //};
            return Ok(_mapper.Map<GetCategoryDto>(category));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var category = await _categoryRepository.Get(s => s.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            _categoryRepository.DeleteCategory(category.Id);
            await _categoryRepository.SaveAsync();//await hemise savechangesde yazilir ya nece?
            return Ok();
        }



    }
}
