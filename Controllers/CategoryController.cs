using Microsoft.AspNetCore.Mvc;
using MiniLibraryAPI.DTOs;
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
    public async Task<ActionResult<Category>> AddCategory([FromBody] AddCategoryDto categoryDto)
    {
        var createdCategory = await service.AddCategory(categoryDto);
        return Ok(createdCategory);
    }

    [HttpGet("AllCategories")]
    public async Task<Response<ResponseGetList<List<Category>>>> GetCategoriesAsync([FromQuery]CategoryFilter filter)
    {
        return await service.GetCategoriesAsync(filter);
    }

    [HttpGet("{id}")]
    public async Task<Response<Category>> GetCategoryByIdAsync(int id)
    {
        return await service.GetCategoryByIdAsync(id);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateCategory([FromBody] UpdateCategoryDto categoryDto)
    {
        return await service.UpdateCategory(categoryDto);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteCategoryAsync(int id)
    {
        return await service.DeleteCategory(id);
    }
    
}