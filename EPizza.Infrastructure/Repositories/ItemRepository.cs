using AutoMapper;
using AutoMapper.QueryableExtensions;
using EPizza.Domain.Interfaces.Repository;
using EPizza.Domain.Models;
using EPizza.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace EPizza.Infrastructure.Repositories
{
    public class ItemRepository : BaseRepository, IItemRepository
    {
        public ItemRepository(
            EPizzaDbContext dbContext, 
            IMapper mapper) : base(dbContext, mapper)
        {
        }

        public async Task<IEnumerable<ItemDomain>> GetItems()
        {
            var data =
                await _dbContext.Items.ProjectTo<ItemDomain>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return data.AsEnumerable();
        }
    }
}
