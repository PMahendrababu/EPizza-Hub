using EPizza.Domain.Models;

namespace EPizza.Domain.Interfaces.Repository
{
    public interface ICartRepository
    {
        Task<CartDomain> GetByIdAsync(Guid guid);
        Task AddAsync(CartDomain cartDomain);
        Task<int> GetCartItemsCountAsnc(Guid cartId);
        Task<CartDomain> GetCartDetailAsync(Guid cartId);
        Task<int> UpdateCartUserAsync(Guid cartId, int userId);
        Task<bool> DeleteItemFromCartAsync(Guid cartId, int itemId);
        Task<int> UpdateItemQuantity(Guid cartId, int itemId, int quantity);
    }
}
