using EPizza.Domain.Models;


namespace EPizza.Domain.Interfaces.Repository
{
    public interface IOrderRepository
    {
        Task AddOrderAsync(OrderDomain order);
    }
}
