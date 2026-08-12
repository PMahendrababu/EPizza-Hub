using AutoMapper;
using EPizza.Application.DTOs.Request;
using EPizza.Domain.Models;

namespace EPizza.Application.Mapper
{
    public class UserServiceMappingExtension : Profile
    {
        public UserServiceMappingExtension()
        {

            CreateMap<CreateUserRequestDto, UserDomain>();
        }
    }
}
