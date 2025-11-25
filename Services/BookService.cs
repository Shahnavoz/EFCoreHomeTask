using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.DTOs.Filters;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public class BookService(ApplicationDbContext context):IBookService
{
    public async Task<List<Book>> GetAllBooksAsync(BookFilter filter)
    {
        var query= context.Books.Include(b=>b.Category).Include(b=>b.Author).AsQueryable();
        if (filter.Id != null)
        {
            query = query.Where(b => b.Id == filter.Id);
        }
        if(!string.IsNullOrEmpty(filter.Name))
        {
            query = query.Where(b => b.Name.Contains(filter.Name));
        }

        if (!string.IsNullOrEmpty(filter.Description))
        {
            query = query.Where(b => b.Description.Contains(filter.Description));
        }

        if (filter.CategoryId != null)
        {
            query = query.Where(b => b.CategoryId == filter.CategoryId);
        }

        if (filter.AuthorId != null)
        {
            query = query.Where(b => b.AuthorId == filter.AuthorId);
        }
        
        return await query.ToListAsync();
        

        
    }

    public async Task<Response<Book>> GetBookByIdAsync(int id)
    {
        var book=await context.Books.FirstOrDefaultAsync(b => b.Id == id);
        return book==null ? new Response<Book>(HttpStatusCode.InternalServerError,"Not found")
            : new Response<Book>(HttpStatusCode.OK,"Found successfuly",book);
    }

    public async Task<Response<string>> CreateBookAsync(Book book)
    {
       var result= context.Books.Add(book);
        await context.SaveChangesAsync();
        return result == null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
            : new Response<string>(HttpStatusCode.OK, "Created successfuly");
    }

    public async Task<Response<string>> UpdateBookAsync(Book book)
    {
        var result= context.Books.FirstOrDefaultAsync(b=>b.Id == book.Id);
        if(result == null) return  new Response<string>(HttpStatusCode.InternalServerError, "Not found");
        context.Entry(result).CurrentValues.SetValues(book);
        await context.SaveChangesAsync();
        return result == null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
            : new Response<string>(HttpStatusCode.OK, "Updated successfuly");
        

    }

    public async Task<Response<string>> DeleteBookAsync(int id)
    {
        var result = context.Books.Where(b => b.Id == id).ExecuteDeleteAsync();
        return result == null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
            : new Response<string>(HttpStatusCode.OK, "Deleted successfuly");
    }
}