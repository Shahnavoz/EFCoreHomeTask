using System.Net;
using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public class AuthorService(ApplicationDbContext context):IAuthorService
{
    public async Task<List<Author>> GetAllAuthorsAsync()
    {
        return await context.Authors.ToListAsync();
    }

    public async Task<Response<Author>> GetAuthorByIdAsync(int id)
    {
        var author = await context.Authors.FirstOrDefaultAsync(b => b.Id == id);
        return author==null ? new Response<Author>(HttpStatusCode.InternalServerError, "Not found")
            : new Response<Author>(HttpStatusCode.OK,"Found successfully!", author);
    }

    public async Task<Response<string>> CreateAuthorAsync(Author author)
    {
        var result= context.Authors.Add(author);
        await context.SaveChangesAsync();
        return result==null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
                : new Response<string>(HttpStatusCode.OK, "Created successfully!");
    }

    public async Task<Response<string>> UpdateAuthorAsync(Author author)
    {
        var result = await context.Authors.FirstOrDefaultAsync(b => b.Id == author.Id);
        
        if (result==null) return new Response<string>(HttpStatusCode.InternalServerError, "Not found");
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