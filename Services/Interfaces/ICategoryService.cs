using MiniLibraryAPI.DTOs;
using MiniLibraryAPI.DTOs.Filters;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public interface ICategoryService
{
    Task<Category> AddCategory(AddCategoryDto categoryDto);
    Task<Response<ResponseGetList<List<Category>>>> GetCategoriesAsync(CategoryFilter f);
    Task<Response<Category>> GetCategoryByIdAsync(long id);
    Task<Response<string>> UpdateCategory(UpdateCategoryDto categoryDto);
    Task<Response<string>> DeleteCategory(int id);
}