using System.Net;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.DTOs.AuthorDto;
using MiniLibraryAPI.DTOs.Filters;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public class AuthorService(ApplicationDbContext context,IMapper mapper):IAuthorService
{
    public async Task<Response<ResponseGetList<List<Author>>>> GetAllAuthorsAsync(AuthorFilter filter)
    {
        var query= context.Authors.AsQueryable();
        if (filter.Id != null)
        {
            query = query.Where(a => a.Id == filter.Id);
        }

        if (!string.IsNullOrEmpty((filter.FirstName)))
        {
            query = query.Where(a => a.FirstName.Contains(filter.FirstName));
        }
        if (!string.IsNullOrEmpty((filter.LastName)))
        {
            query = query.Where(a => a.LastName.Contains(filter.LastName));
        }


        return new Response<ResponseGetList<List<Author>>>(
            HttpStatusCode.OK,
            "Successfuly!",
            new ResponseGetList<List<Author>>
            {
                Payload = await query
                    .Skip((filter.Page - 1) * filter.Size)
                    .Take(filter.Size).ToListAsync(),
                Page = filter.Page,
                Size = filter.Size,
                TotalRecords = await query.CountAsync()
            }
        );
    }

    public async Task<Response<Author>> GetAuthorByIdAsync(int id)
    {
        var author = await context.Authors.FirstOrDefaultAsync(b => b.Id == id);
        return author==null ? new Response<Author>(HttpStatusCode.InternalServerError, "Not found")
            : new Response<Author>(HttpStatusCode.OK,"Found successfully!", author);
    }

    public async Task<Response<string>> CreateAuthorAsync(AddAuthorDto author)
    {
        var result= mapper.Map<Author>(author);
        context.Authors.Add(result);
        await context.SaveChangesAsync();
        return result==null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
                : new Response<string>(HttpStatusCode.OK, "Created successfully!");
    }

    public async Task<Response<string>> UpdateAuthorAsync(UpdateAuthorDto author)
    {
        var result = await GetAuthorByIdAsync(author.Id);
        
        if (result==null) return new Response<string>(HttpStatusCode.InternalServerError, "Not found");
        result.Data.FirstName = author.FirstName;
        context.Entry(result).CurrentValues.SetValues(author);
        await context.SaveChangesAsync();
        return result==null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
            : new Response<string>(HttpStatusCode.OK, "Updated successfully!");
    }

    public async Task<Response<string>> DeleteAuthorAsync(int id)
    {
        var result = context.Authors.Where(a => a.Id == id).ExecuteDeleteAsync();
        return result == null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
         : new Response<string>(HttpStatusCode.OK, "Deleted successfully!");
    }
}