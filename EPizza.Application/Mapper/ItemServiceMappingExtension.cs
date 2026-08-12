using AutoMapper;
using EPizza.Application.DTOs.Response;
using EPizza.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Application.Mapper
{
    public class ItemServiceMappingExtension : Profile
    {

        public ItemServiceMappingExtension()
        {
            CreateMap<ItemDomain, ItemReponseDto>();
        }
    }
}
