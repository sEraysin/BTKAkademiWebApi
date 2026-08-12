using AutoMapper;
using Entities.DataTransferObjects;
using Entities.Models;

namespace Services.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // DTO'ları oluşturduğunda buraya ekleyeceksin.
            CreateMap<Book, BookDto>();
            CreateMap<BookDtoForInsertion, Book>();
            CreateMap<BookDtoForUpdate, Book>().ReverseMap();
            CreateMap<UserForRegistrationDto, User>();
        }
    }
}
