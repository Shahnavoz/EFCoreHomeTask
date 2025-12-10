using System.Net;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.DTOs.BookDto;
using MiniLibraryAPI.DTOs.Filters;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public class BookService(ApplicationDbContext context,IMapper mapper):IBookService
{
    public async Task<Response<ResponseGetList<List<Book>>>> GetAllBooksAsync(BookFilter filter)
    {
        var query= context.Books
            .Include(b=>b.Category)
            .Include(b=>b.Author)
            .AsQueryable();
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
        return new Response<ResponseGetList<List<Book>>>
            (HttpStatusCode.OK,
                "Success!",
                new ResponseGetList<List<Book>>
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

    public async Task<Response<Book>> GetBookByIdAsync(int id)
    {
        var book=await context.Books.FirstOrDefaultAsync(b => b.Id == id);
        return book==null ? new Response<Book>(HttpStatusCode.InternalServerError,"Not found")
            : new Response<Book>(HttpStatusCode.OK,"Found successfuly",book);
    }

    public async Task<Response<string>> CreateBookAsync(AddBookDto bookDto)
    {
        var book=mapper.Map<Book>(bookDto);
        context.Books.Add(book);
        await context.SaveChangesAsync();
        return book == null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
            : new Response<string>(HttpStatusCode.OK, "Created successfuly!");
    }

    public async Task<Response<string>> UpdateBookAsync(UpdateBookDto book)
    {
        var updated = await GetBookByIdAsync(book.Id);
        if(updated == null) return  new Response<string>(HttpStatusCode.InternalServerError, "Not found");
        updated.Data.Name = book.Name;
        updated.Data.CategoryId = book.CategoryId;
        context.Entry(updated).CurrentValues.SetValues(book);
        await context.SaveChangesAsync();
        return updated == null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
            : new Response<string>(HttpStatusCode.OK, "Updated successfuly");
        

    }

    public async Task<Response<string>> DeleteBookAsync(int id)
    {
        var result = context.Books.Where(b => b.Id == id).ExecuteDeleteAsync();
        return result == null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
            : new Response<string>(HttpStatusCode.OK, "Deleted successfuly");
    }
}