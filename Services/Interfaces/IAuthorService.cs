using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public interface IAuthorService
{
    Task<List<Author>> GetAllAuthorsAsync();
    Task<Response<Author>> GetAuthorByIdAsync(int id);
    Task<Response<string>> CreateAuthorAsync(Author author);
    Task<Response<string>> UpdateAuthorAsync(Author author);
    Task<Response<string>> DeleteAuthorAsync(int id);
}