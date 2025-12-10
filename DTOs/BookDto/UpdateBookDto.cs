namespace MiniLibraryAPI.DTOs.BookDto;

public class UpdateBookDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public long CategoryId { get; set; }
}