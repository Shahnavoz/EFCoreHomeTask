using MiniLibraryAPI.Data;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public interface IOrderService
{
    Task<List<Order>> GetAllOrdersAsync();
    Task<Response<Order>> GetOrderAsync(int id);
    Task<Response<string>> CreateOrderAsync(Order order);
    Task<Response<string>> UpdateOrderAsync(Order order);
    Task<Response<string>> DeleteOrderAsync(int id);
}