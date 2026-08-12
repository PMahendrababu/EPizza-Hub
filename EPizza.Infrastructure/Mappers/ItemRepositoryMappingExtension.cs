using AutoMapper;
using EPizza.Domain.Models;
using EPizza.Infrastructure.Entities;

namespace EPizza.Infrastructure.Mappers
{
    public class ItemRepositoryMappingExtension : Profile
    {

        public ItemRepositoryMappingExtension()
        {
            CreateMap<Item, ItemDomain>();
        }
    }
}
