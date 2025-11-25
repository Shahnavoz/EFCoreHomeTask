using Microsoft.AspNetCore.Mvc;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Responses;
using MiniLibraryAPI.Services;

namespace MiniLibraryAPI.Controllers;
[Route("api/[controller]")]
[ApiController]
public class AuthorController(IAuthorService  service):ControllerBase
{
    [HttpGet("AllAuthors")]
    public async Task<List<Author>> GetAllAuthorsAsync()
    {
        return await service.GetAllAuthorsAsync();
    }

    [HttpGet]
    public async Task<Response<Author>> GetAuthorAsync(int id)
    {
        return await service.GetAuthorByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> CreateAuthorAsync([FromBody] Author author)
    {
        return await service.CreateAuthorAsync(author);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateAuthorAsync([FromBody] Author author)
    {
        return await service.UpdateAuthorAsync(author);
    }
    [HttpDelete]
    public async Task<Response<string>> DeleteAuthorAsync(int id)
    {
        return await service.DeleteAuthorAsync(id);
    }
    
}