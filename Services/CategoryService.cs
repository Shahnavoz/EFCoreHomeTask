using System.Net;
using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.DTOs.Filters;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public class CategoryService(ApplicationDbContext context) : ICategoryService
{
    public async Task<Category> AddCategory(Category category)
    {
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return category;
    }
    public async Task<List<Category>> GetCategoriesAsync(CategoryFilter filter)
    {
        var query= context.Categories.Include(c=>c.Books).ThenInclude(b=>b.Author).AsQueryable();
        
        if (filter.Id!=null)
        {
            query = query.Where(x => x.Id == filter.Id);
        }
        if (!string.IsNullOrEmpty(filter.Name))
        {
            query = query.Where(x => x.Name.Contains(filter.Name));
        }
        if (!string.IsNullOrEmpty(filter.Description))
        {
            query = query.Where(x => x.Description != null && x.Description.Contains(filter.Description));
        }
        return await query.ToListAsync();
        
    }

    public async Task<Response<Category>> GetCategoryByIdAsync(int id)
    {
        var category=await context.Categories.FirstOrDefaultAsync(c=>c.Id==id);
        return category==null ? new Response<Category>(HttpStatusCode.InternalServerError,"Internal Server Error!")
            : new Response<Category>(HttpStatusCode.OK,"Found successfully",category);
    }

    public async Task<Response<string>> UpdateCategory(Category category)
    {
       var result= context.Categories.FirstOrDefaultAsync(c=>c.Id==category.Id);
       if (result == null) return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error!");
       
       context.Entry(result).CurrentValues.SetValues(category);
        await context.SaveChangesAsync();
        
        return new Response<string>(HttpStatusCode.OK,"Updated successfully");
    }

    public async Task<Response<string>> DeleteCategory(int id)
    {
        var result = await context.Categories.Where(c => c.Id == id).ExecuteDeleteAsync();
        
        return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Deleted successfully")
            : new Response<string>(HttpStatusCode.OK,"Deleted successfully");
    }
}