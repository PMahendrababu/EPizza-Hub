using AutoMapper;
using EPizza.Infrastructure.Entities;

namespace EPizza.Infrastructure.Repositories
{
    public abstract class BaseRepository
    {
        public readonly EPizzaDbContext _dbContext;
        public readonly IMapper _mapper;

        public BaseRepository(EPizzaDbContext dbContext,
            IMapper mapper)
        {
            this._dbContext = dbContext;
            this._mapper = mapper;
        }

        protected async Task<int> CommitAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
