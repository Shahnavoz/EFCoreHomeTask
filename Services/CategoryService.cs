using System.Net;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.DTOs;
using MiniLibraryAPI.DTOs.Filters;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public class CategoryService(ApplicationDbContext context,IMapper mapper) : ICategoryService
{
    public async Task<Category> AddCategory(AddCategoryDto categoryDto)
    {
        var category = mapper.Map<Category>(categoryDto);
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return category;
    }
    public async Task<Response<ResponseGetList<List<Category>>>> GetCategoriesAsync(CategoryFilter f)
    {
        var query= context.Categories
            .Include(c=>c.Books)
            .ThenInclude(c=>c.Author)
            .AsQueryable();
        
        if (f.Id!=null)
        {
            query = query.Where(x => x.Id == f.Id);
        }
        if (!string.IsNullOrEmpty(f.Name))
        {
            query = query.Where(x => x.Name.Contains(f.Name));
        }
        if (!string.IsNullOrEmpty(f.Description))
        {
            query = query.Where(x => x.Description != null && x.Description.Contains(f.Description));
        }
        return new Response<ResponseGetList<List<Category>>>(
            HttpStatusCode.OK,
            "Success!",
            new ResponseGetList<List<Category>>
            {
                Payload = await query
                    .Skip((f.Page-1)*f.Size)
                    .Take(f.Size).ToListAsync(),
                Page=f.Page,
                Size=f.Size,
                TotalRecords = await query
                    .CountAsync()
            });
        
    }

    public async Task<Response<Category>> GetCategoryByIdAsync(long id)
    {
        var category=await context.Categories.FirstOrDefaultAsync(c=>c.Id==id);
        return category==null ? new Response<Category>(HttpStatusCode.InternalServerError,"Internal Server Error!")
            : new Response<Category>(HttpStatusCode.OK,"Found successfully",category);
    }

    public async Task<Response<string>> UpdateCategory(UpdateCategoryDto categoryDto)
    {
       var result= await GetCategoryByIdAsync(categoryDto.Id);
       if (result == null)
       {
           throw new KeyNotFoundException("Category not found");
       }
       
       result.Data.Name=categoryDto.Name;
       result.Data.Description=categoryDto.Description;
       var r=context.Categories.Update(result.Data);
       return r==null ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
           :new Response<string>(HttpStatusCode.OK,"Updated successfully");
       /*if (result == null) return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error!");
       
       context.Entry(result).CurrentValues.SetValues(categoryDto);
        await context.SaveChangesAsync();
        
        return new Response<string>(HttpStatusCode.OK,"Updated successfully");*/
    }

    public async Task<Response<string>> DeleteCategory(int id)
    {
        var result = await context.Categories.Where(c => c.Id == id).ExecuteDeleteAsync();
        
        return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Deleted successfully")
            : new Response<string>(HttpStatusCode.OK,"Deleted successfully");
    }
}