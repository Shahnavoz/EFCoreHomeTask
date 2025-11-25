using Microsoft.AspNetCore.Mvc;
using MiniLibraryAPI.DTOs.Filters;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;
using MiniLibraryAPI.Services;

namespace MiniLibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController(ICategoryService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Category>> AddCategory([FromBody] Category category)
    {
        var createdCategory = await service.AddCategory(category);
        return Ok(createdCategory);
    }

    [HttpGet("AllCategories")]
    public async Task<List<Category>> GetCategoriesAsync([FromQuery]CategoryFilter filter)
    {
        return await service.GetCategoriesAsync(filter);
    }

    [HttpGet("{id}")]
    public async Task<Response<Category>> GetCategoryByIdAsync(int id)
    {
        return await service.GetCategoryByIdAsync(id);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateCategory([FromBody] Category category)
    {
        return await service.UpdateCategory(category);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteCategoryAsync(int id)
    {
        return await service.DeleteCategory(id);
    }
    
}