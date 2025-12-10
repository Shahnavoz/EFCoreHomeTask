namespace MiniLibraryAPI.DTOs.Filters;

public class AuthorFilter
{
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 10;
    public long Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}