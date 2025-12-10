using Microsoft.AspNetCore.Mvc;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.DTOs.AuthorDto;
using MiniLibraryAPI.DTOs.Filters;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;
using MiniLibraryAPI.Services;

namespace MiniLibraryAPI.Controllers;
[Route("api/[controller]")]
[ApiController]
public class AuthorController(IAuthorService  service):ControllerBase
{
    [HttpGet("AllAuthors")]
    public async Task<Response<ResponseGetList<List<Author>>>> GetAllAuthorsAsync([FromQuery]AuthorFilter filter)
    {
        return await service.GetAllAuthorsAsync(filter);
    }

    [HttpGet]
    public async Task<Response<Author>> GetAuthorAsync(int id)
    {
        return await service.GetAuthorByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> CreateAuthorAsync( AddAuthorDto author)
    {
        return await service.CreateAuthorAsync(author);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateAuthorAsync([FromBody] UpdateAuthorDto author)
    {
        return await service.UpdateAuthorAsync(author);
    }
    [HttpDelete]
    public async Task<Response<string>> DeleteAuthorAsync(int id)
    {
        return await service.DeleteAuthorAsync(id);
    }
    
}