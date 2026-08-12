using AutoMapper;
using EPizza.Domain.Interfaces.Repository;
using EPizza.Domain.Models;
using EPizza.Infrastructure.Entities;
using EPizza.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace EPizza.Infrastructure.Repositories
{
    public class CartRepository : BaseRepository, ICartRepository
    {
        public CartRepository(
            EPizzaDbContext dbContext, IMapper mapper) : base(dbContext, mapper)
        {
        }

        public async Task AddAsync(CartDomain cartDomain)
        {
            var cart = _mapper.Map<Cart>(cartDomain);
            await _dbContext.Carts.AddAsync(cart);
        }

        public async Task<bool> DeleteItemFromCartAsync(Guid cartId, int itemId)
        {
            var cartItems =
                await _dbContext.CartItems.FirstOrDefaultAsync(x => x.CartId == cartId && x.ItemId == itemId);

            if (cartItems != null)
            {
                _dbContext.CartItems.Remove(cartItems);

                return await CommitAsync() > 0;
            }

            return false;
        }

        public async Task<CartDomain> GetByIdAsync(Guid guid)
        {
            var cart = await _dbContext.Carts.FindAsync(guid);
            return _mapper.Map<CartDomain>(cart);
        }

        public async Task<CartDomain> GetCartDetailAsync(Guid cartId)
        {

            var result = await _dbContext.Carts
                .Where(x => x.Id == cartId && x.IsActive)
                .Include(x => x.CartItems)
                .ThenInclude(ci => ci.Item)
                .FirstOrDefaultAsync();

            return result.ToDomain();
        }

        public async Task<int> GetCartItemsCountAsnc(Guid cartId)
        {
            var itemCount = await _dbContext.CartItems.Where(x => x.CartId == cartId).CountAsync();
            return itemCount;
        }

        public async Task<int> UpdateCartUserAsync(Guid cartId, int userId)
        {
            var cart =
                await _dbContext.Carts.FirstOrDefaultAsync(x => x.Id == cartId);

            if (cart is not null)
                cart.UserId = userId;

            return await CommitAsync();
        }

        public async Task<int> UpdateItemQuantity(Guid cartId, int itemId, int quantity)
        {
            var currentItems = await _dbContext
                                            .CartItems
                                                .Where(x => x.CartId == cartId
                                                       && x.ItemId == itemId)
                                                .FirstOrDefaultAsync();

            currentItems.Quantity = quantity;
            _dbContext.Entry(currentItems).State = EntityState.Modified;
            return await CommitAsync();
        }
    }
}
