using AutoMapper;
using EPizza.Application.DTOs.Request;
using EPizza.Application.Interfaces;
using EPizza.Domain.Interfaces.Repository;
using EPizza.Domain.Models;
using System.Collections.Specialized;


namespace EPizza.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IMapper mapper;
        private readonly IPaymentRepository paymentRepository;
        private readonly IOrderRepository orderRepository;

        public PaymentService(IMapper mapper,
            IPaymentRepository paymentRepository,
            IOrderRepository orderRepository)
        {
            this.mapper = mapper;
            this.paymentRepository = paymentRepository;
            this.orderRepository = orderRepository;
        }

        public async Task<string> CapturePaymentDetailsAsync(PaymentRequestDto requestDto)
        {

            var paymentDomain = mapper.Map<PaymentDomain>(requestDto);

            if (requestDto.Order is not null)
            {
                var orderDomain = mapper.Map<OrderDomain>(requestDto.Order);

                orderDomain.UserId = requestDto.UserId;
                orderDomain.PaymentId = requestDto.PaymentId;

                await orderRepository.AddOrderAsync(orderDomain);
            }

            await paymentRepository.AddPaymentAsync(paymentDomain);

            await paymentRepository.CommitPaymentDetailsAsync();

            return await
                Task.FromResult("PaymentCompleted");


        }
    }
}
