using MiniLibraryAPI.DTOs.BookDto;
using MiniLibraryAPI.DTOs.Filters;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public interface IBookService
{
    Task<Response<ResponseGetList<List<Book>>>> GetAllBooksAsync(BookFilter filter);
    Task<Response<Book>> GetBookByIdAsync(int id);
    Task<Response<string>> CreateBookAsync(AddBookDto bookDto);
    Task<Response<string>> UpdateBookAsync(UpdateBookDto book);
    Task<Response<string>> DeleteBookAsync(int id);
    
}