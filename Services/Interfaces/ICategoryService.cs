using MiniLibraryAPI.DTOs.Filters;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public interface ICategoryService
{
    Task<Category> AddCategory(Category category);
    Task<List<Category>> GetCategoriesAsync(CategoryFilter filter);
    Task<Response<Category>> GetCategoryByIdAsync(int id);
    Task<Response<string>> UpdateCategory(Category category);
    Task<Response<string>> DeleteCategory(int id);
}