using Microsoft.AspNetCore.Mvc;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;
using MiniLibraryAPI.Services;

namespace MiniLibraryAPI.Controllers;
[ApiController]
[Route("[controller]")]
public class OrderController(IOrderService service):ControllerBase
{
    [HttpGet("GetOrders")]
    public async Task<List<Order>> GetOrdersAsync()
    {
        return await service.GetAllOrdersAsync();
    }

    [HttpGet]
    public async Task<Response<Order>> GetOrderAsync(int id)
    {
        return await service.GetOrderAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> CreateOrderAsync(Order order)
    {
        return await service.CreateOrderAsync(order);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateOrderAsync(Order order)
    {
        return await service.UpdateOrderAsync(order);
    }
    
    [HttpDelete]
    public async Task<Response<string>> DeleteOrderAsync(int id)
    {
        return await service.DeleteOrderAsync(id);
    } 
}