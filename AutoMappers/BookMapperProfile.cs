using AutoMapper;
using MiniLibraryAPI.DTOs.BookDto;
using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.DTOs;

public class BookMapperProfile:Profile
{
    public BookMapperProfile()
    {
        CreateMap<AddBookDto, Book>().ReverseMap();
        CreateMap<UpdateBookDto, Book>().ReverseMap();
    }
    
}