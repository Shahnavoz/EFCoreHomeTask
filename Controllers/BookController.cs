using Microsoft.AspNetCore.Mvc;
using MiniLibraryAPI.DTOs.Filters;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;
using MiniLibraryAPI.Services;

namespace MiniLibraryAPI.Controllers;
[Route("api/[controller]")]
[ApiController]
public class BookController(IBookService  service):ControllerBase
{
    [HttpGet("AllBooks")]
    public async Task<List<Book>> GetAllBooksAsync([FromQuery]BookFilter filter)
    {
        return await service.GetAllBooksAsync(filter);
    }

    [HttpGet("GetBookById/{id}")]
    public async Task<Response<Book>> GetBookByIdAsync(int id)
    {
        return await service.GetBookByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddBookAsync([FromBody] Book book)
    {
        return await service.CreateBookAsync(book);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateBookAsync([FromBody] Book book)
    {
        return await service.UpdateBookAsync(book);
    }
    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteBookAsync(int id)
    {
        return await service.DeleteBookAsync(id);
    }
    
}