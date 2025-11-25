using Microsoft.AspNetCore.Mvc;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.Data.Migrations;
using MiniLibraryAPI.Responses;
using MiniLibraryAPI.Services;
using BookOrders = MiniLibraryAPI.Entities.BookOrders;

namespace MiniLibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookOrderController(IBookOrderService service) : ControllerBase
{
    [HttpGet("GetAllBookOrders")]
    public async Task<List<BookOrders>> GetBookOrdersAsync()
    {
        return await service.GetAllBookOrdersAsync();
    }

    [HttpGet]
    public async Task<Response<BookOrders>> GetBookOrderByIdAsync(int id)
    {
        return await service.GetBookOrderByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddBookOrderAsync(BookOrders bookOrder)
    {
        return await service.AddBookOrderAsync(bookOrder);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateBookOrderAsync(BookOrders bookOrder)
    {
        return await service.UpdateBookOrderAsync(bookOrder);
    }

    [HttpDelete]
    public async Task<Response<string>> DeleteBookOrderAsync(int id)
    {
        return await service.DeleteBookOrderAsync(id);
    }
}