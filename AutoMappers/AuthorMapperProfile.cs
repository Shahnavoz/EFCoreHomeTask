using AutoMapper;
using MiniLibraryAPI.DTOs.AuthorDto;
using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.DTOs;

public class AuthorMapperProfile:Profile
{
    public AuthorMapperProfile()
    {
        CreateMap<AddAuthorDto, Author>().ReverseMap();
        CreateMap<UpdateAuthorDto, Author>().ReverseMap();
    }
}