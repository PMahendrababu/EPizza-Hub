using EPizza.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Domain.Interfaces.Repository
{
    public interface IPaymentRepository
    {
        Task AddPaymentAsync(PaymentDomain paymentDomain);

        Task<int> CommitPaymentDetailsAsync();
    }
}
