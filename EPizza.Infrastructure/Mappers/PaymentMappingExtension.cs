using AutoMapper;
using EPizza.Domain.Models;
using EPizza.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Infrastructure.Mappers
{
    public class PaymentMappingExtension : Profile
    {
        public PaymentMappingExtension()
        {
            CreateMap<PaymentDomain, PaymentDetail>()
                .ForMember(dest => dest.Id, option => option.MapFrom(src => src.PaymentId))
                .ForMember(dest => dest.CreatedDate, option => option.MapFrom(src => DateTime.UtcNow));


            CreateMap<OrderDomain, Order>()
                  .ForMember(dest => dest.Id, option => option.MapFrom(src => src.OrderId))
                 .ForMember(dest => dest.CreatedDate, option => option.MapFrom(src => DateTime.UtcNow));

            CreateMap<OrderItemDomain, OrderItem>();
        }
    }
}
