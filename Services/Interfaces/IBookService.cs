using MiniLibraryAPI.DTOs.Filters;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public interface IBookService
{
    Task<List<Book>> GetAllBooksAsync(BookFilter filter);
    Task<Response<Book>> GetBookByIdAsync(int id);
    Task<Response<string>> CreateBookAsync(Book book);
    Task<Response<string>> UpdateBookAsync(Book book);
    Task<Response<string>> DeleteBookAsync(int id);
    
}