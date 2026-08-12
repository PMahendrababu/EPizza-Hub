using EPizza.Domain.Models;

namespace EPizza.Domain.Interfaces.Repository
{
    public interface ICartItemRepository
    {
        Task<CartItemDomain> GetCartItemsAsync(Guid cartId, int itemId);
        Task AddAsync(CartItemDomain cartItemDomain);
        Task<int> CommitCartAsync();
        Task UpdateAsync(CartItemDomain cartItemDomain, int id);

    }
}
