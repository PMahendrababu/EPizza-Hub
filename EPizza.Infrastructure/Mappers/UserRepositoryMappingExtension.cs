using AutoMapper;
using EPizza.Domain.Models;
using EPizza.Infrastructure.Entities;

namespace EPizza.Infrastructure.Mappers
{
    public class UserRepositoryMappingExtension : Profile
    {
        public UserRepositoryMappingExtension()
        {
            CreateMap<UserDomain, User>();
        }
    }
}
