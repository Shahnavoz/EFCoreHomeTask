using MiniLibraryAPI.DTOs.AuthorDto;
using MiniLibraryAPI.DTOs.Filters;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;

namespace MiniLibraryAPI.Services;

public interface IAuthorService
{
    Task<Response<ResponseGetList<List<Author>>>> GetAllAuthorsAsync(AuthorFilter filter);
    Task<Response<Author>> GetAuthorByIdAsync(int id);
    Task<Response<string>> CreateAuthorAsync(AddAuthorDto authorDto);
    Task<Response<string>> UpdateAuthorAsync(UpdateAuthorDto author);
    Task<Response<string>> DeleteAuthorAsync(int id);
}