using AutoMapper;
using EPizza.Domain.Interfaces.Repository;
using EPizza.Domain.Models;
using EPizza.Infrastructure.Entities;

namespace EPizza.Infrastructure.Repositories
{
    public class PaymentRepository : BaseRepository, IPaymentRepository
    {
        public PaymentRepository(EPizzaDbContext dbContext, IMapper mapper) : base(dbContext, mapper)
        {
        }

        public async Task AddPaymentAsync(PaymentDomain paymentDomain)
        {
            var payment = _mapper.Map<PaymentDetail>(paymentDomain);

            _dbContext.PaymentDetails.AddAsync(payment);
        }

       public Task<int> CommitPaymentDetailsAsync()
        {
            return CommitAsync();
        }
    }
}
