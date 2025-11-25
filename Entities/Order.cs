using System.ComponentModel.DataAnnotations;

namespace MiniLibraryAPI.Entities;

public class Order
{
    public int Id { get; set; }
    public int OrderNumber { get; set; }
    public string CustomerName { get; set; }
    public string CustomerEmail { get; set; }
    [MaxLength(12)]
    public string CustomerPhone { get; set; }
    public DateTime OrderDate { get; set; }
    public ICollection<BookOrders>? BookOrders { get; set; }
    
}