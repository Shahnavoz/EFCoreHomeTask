using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public interface IBookOrderService
{
    Task<List<BookOrders>>  GetAllBookOrdersAsync();
    Task<Response<BookOrders>> GetBookOrderByIdAsync(int id);
    Task<Response<string>> AddBookOrderAsync(BookOrders bookOrder);
    Task<Response<string>> UpdateBookOrderAsync(BookOrders bookOrder);
    Task<Response<string>> DeleteBookOrderAsync(int id);
}