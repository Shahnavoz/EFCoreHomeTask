using System.Net;
using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public class OrderService(ApplicationDbContext context):IOrderService
{
    public async Task<List<Order>> GetAllOrdersAsync()
    {
        return await context.Orders.Include(o=>o.BookOrders).ToListAsync();
    }

    public async Task<Response<Order>> GetOrderAsync(int id)
    {
        var order=await context.Orders.FirstOrDefaultAsync(b=>b.Id == id);
        return order==null ? new Response<Order>(HttpStatusCode.InternalServerError,"Internal Server Error!")
            : new Response<Order>(HttpStatusCode.OK,"Found successfully!",order);
    }

    public async Task<Response<string>> CreateOrderAsync(Order order)
    {
        var result =  context.Orders.Add(order);
        await context.SaveChangesAsync();
        return result == null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
            : new Response<string>(HttpStatusCode.OK,"Created successfully!");
    }

    public async Task<Response<string>> UpdateOrderAsync(Order order)
    {
      /*  var result = await context.Orders.FirstOrDefaultAsync(b => b.Id == order.Id);
        if (result == null)  return new Response<string>(HttpStatusCode.InternalServerError, "Not found");
        context.Entry(result).CurrentValues.SetValues(order);
        return result == null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
            : new Response<string>(HttpStatusCode.OK,"Updated successfully!");*/
      var result =  context.Orders.Update(order);
      return result == null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found")
          : new Response<string>(HttpStatusCode.OK,"Updated successfully!");
    }

    public async Task<Response<string>> DeleteOrderAsync(int id)
    {
        var result =  context.Orders.Remove(await context.Orders.FirstOrDefaultAsync(b=>b.Id == id));
        return result == null ? new Response<string>(HttpStatusCode.InternalServerError, "Not found!")
            : new Response<string>(HttpStatusCode.OK,"Deleted successfully!");
    }
}