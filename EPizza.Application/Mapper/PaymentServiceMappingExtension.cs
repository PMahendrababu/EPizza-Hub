using AutoMapper;
using EPizza.Application.DTOs.Request;
using EPizza.Domain.Models;


namespace EPizza.Application.Mapper
{
    public class PaymentServiceMappingExtension : Profile
    {
        public PaymentServiceMappingExtension()
        {
            CreateMap<PaymentRequestDto, PaymentDomain>();
            CreateMap<OrderRequestDto, OrderDomain>();
            CreateMap<OrderItemRequestDto, OrderItemDomain>();
        }
    }
}
