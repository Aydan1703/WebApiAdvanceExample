using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiAdvanced.DAL.EfCore;
using WebApiAdvanced.DAL.Repositories.Abstract;
using WebApiAdvanced.DAL.UnitOfWork.Abstract;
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
        private readonly IUnitOfWork _unitofwork;

        public CategoryControllers(IMapper mapper, IUnitOfWork unitofwork)
        {
            _unitofwork = unitofwork;
            _mapper = mapper;
        }
        [HttpGet]
        [Authorize(Roles="Admin")]
        public async Task<ActionResult<List<GetCategoryDto>>> GetAll(int page=1,int size=15)
        {

            var categories = await _unitofwork.CategoryRepository.GetPaginatedAsync(page,size);//bu method hardan gelirrrr
            return Ok(_mapper.Map<GetCategoryDto>(categories));
        }
        [HttpPost]
        public async Task<ActionResult<GetCategoryDto>> Create(UpdatedCategoryDto dto)
        {
            Category category=_mapper.Map<Category>(dto);
            await _unitofwork.CategoryRepository.AddEntityAsync(category);
            await _unitofwork.SaveAsync();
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
            await _unitofwork.SaveAsync();
            return NoContent();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<GetCategoryDto>> GetCategoryById(Guid id) 
        {
            Category category=await _unitofwork.CategoryRepository.Get(c=>c.Id == id);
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
            var category = await _unitofwork.CategoryRepository.Get(s => s.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            _unitofwork.CategoryRepository.DeleteEntity(category.Id);
            await _unitofwork.SaveAsync();//await hemise savechangesde yazilir ya nece?
            return Ok();
        }



    }
}
