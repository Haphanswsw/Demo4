using AutoMapper;
using BusinessObjects.Models;
using FPolyLibrary.Models;

namespace FPolyLibrary.AutoMapper
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Book, BookDTO>().ReverseMap();
            CreateMap<Book, AddBookRequestDTO>().ReverseMap();
            CreateMap<Book, UpdateRequestDTO>().ReverseMap();
            CreateMap<User, LoginResponseDTO>().ReverseMap();
        }
    }
}
