namespace MiniLibraryAPI.DTOs.Filters;

public class BookFilter
{
    public long? Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int? AuthorId { get; set; }
    public int? CategoryId { get; set; }
}