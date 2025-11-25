using System.ComponentModel.DataAnnotations;

namespace MiniLibraryAPI.Entities;

public class BookOrders:BaseEntity
{
    public long BookId { get; set; }
    public Book? Book { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    
    
    
}