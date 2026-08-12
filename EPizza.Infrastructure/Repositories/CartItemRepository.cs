using AutoMapper;
using EPizza.Domain.Interfaces.Repository;
using EPizza.Domain.Models;
using EPizza.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace EPizza.Infrastructure.Repositories
{
    public class CartItemRepository : BaseRepository, ICartItemRepository
    {
        public CartItemRepository(
            EPizzaDbContext dbContext, IMapper mapper) : base(dbContext, mapper)
        {
        }

        public async Task AddAsync(CartItemDomain cartItemDomain)
        {
            var cartItem = _mapper.Map<CartItem>(cartItemDomain);
            await _dbContext.CartItems.AddAsync(cartItem);
        }

        public async Task<CartItemDomain> GetCartItemsAsync(Guid cartId, int itemId)
        {
            var cartItemDomains = await _dbContext
                    .CartItems
                    .FirstOrDefaultAsync(
                            x => x.CartId == cartId && x.ItemId == itemId);

            return _mapper.Map<CartItemDomain>(cartItemDomains);
        }

        public async Task<int> CommitCartAsync()
        {
            return await CommitAsync();
        }

        public async Task UpdateAsync(CartItemDomain cartItemDomain,int id)
        {
            var currentRecord = await _dbContext.CartItems.FindAsync(id);

            if(currentRecord != null)
            {
                _mapper.Map(cartItemDomain, currentRecord);
            }
        }
    }
}
