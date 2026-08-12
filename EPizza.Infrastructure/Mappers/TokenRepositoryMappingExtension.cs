using AutoMapper;
using EPizza.Domain.Models;
using EPizza.Infrastructure.Entities;

namespace EPizza.Infrastructure.Mappers
{
    public class TokenRepositoryMappingExtension : Profile
    {
        public TokenRepositoryMappingExtension()
        {
            CreateMap<User, UserDomain>();
            CreateMap<UserToken, UserTokenDomain>();

        }
    }
}
