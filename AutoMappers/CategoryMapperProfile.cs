using AutoMapper;
using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.DTOs;

public class CategoryMapperProfile:Profile
{
    public CategoryMapperProfile()
    {
        CreateMap<AddCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();
        
    }
}