using System.Net;
using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public class BookOrderService(ApplicationDbContext  context):IBookOrderService
{
    public async Task<List<BookOrders>> GetAllBookOrdersAsync()
    {
        return await context.BookOrders.Include(n=>n.Order).Include(b=>b.Book).ToListAsync();
    }

    public async Task<Response<BookOrders>> GetBookOrderByIdAsync(int id)
    {
        var bookOrder = await context.BookOrders.FindAsync(id);
        return bookOrder==null ? new Response<BookOrders>(HttpStatusCode.InternalServerError,"Internal Server Error!")
            : new Response<BookOrders>(HttpStatusCode.OK,"Found Succcessfully!", bookOrder);
    }

    public async Task<Response<string>> AddBookOrderAsync(BookOrders bookOrder)
    {
        var order =  context.BookOrders.Add(bookOrder);
        await context.SaveChangesAsync();
        return order==null ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
            : new Response<string>(HttpStatusCode.OK,"Added Succcessfully!");
    }

    public async Task<Response<string>> UpdateBookOrderAsync(BookOrders bookOrder)
    {
        var result=context.BookOrders.FirstOrDefaultAsync(b=>b.BookId==bookOrder.BookId);
        if(result==null) return new Response<string>(HttpStatusCode.InternalServerError, "Not found");
        context.Entry(result).CurrentValues.SetValues(bookOrder);
        await context.SaveChangesAsync();
        return result == null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
            : new Response<string>(HttpStatusCode.OK,"Updated Succcessfully!");
    }

    public async Task<Response<string>> DeleteBookOrderAsync(int id)
    {
        var result = context.BookOrders.Where(b => b.BookId == id).ExecuteDeleteAsync();
        return result == null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
            : new Response<string>(HttpStatusCode.OK,"Deleted Succcessfully!");
    }
}