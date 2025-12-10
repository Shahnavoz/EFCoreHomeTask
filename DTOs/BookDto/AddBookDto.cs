namespace MiniLibraryAPI.DTOs.BookDto;

public class AddBookDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public long AuthorId { get; set; }
    public long CategoryId { get; set; }
}