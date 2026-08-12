using AutoMapper;
using EPizza.Domain.Interfaces.Repository;
using EPizza.Domain.Models;
using EPizza.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace EPizza.Infrastructure.Repositories
{
    public class TokenRepository : BaseRepository, ITokenRepository
    {
        public TokenRepository(EPizzaDbContext dbContext, IMapper mapper) : base(dbContext, mapper)
        {
        }

        public async Task<UserDomain> GetUserDetails(string userName)
        {
            var userEntity
                 = await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == userName);

            return _mapper.Map<UserDomain>(userEntity);
        }

        public async Task<UserTokenDomain> GetUserTokenAsync(int userId)
        {
            var userToken
                = await _dbContext.UserTokens.FirstOrDefaultAsync(x => x.UserId == userId);

            return _mapper.Map<UserTokenDomain>(userToken);
        }

        public async Task<bool> PersistRefreshToken(UserTokenDomain token)
        {
            // mappper for it
            UserToken usrToken
                 = new UserToken()
                 {
                     AccessToken = token.AccessToken,
                     RefreshToken = token.RefreshToken,
                     RefreshTokenExpiryTime = token.RefreshTokenExpiry,
                     UserId = token.UserId,
                 };


            var previousTokens =
                  _dbContext.UserTokens.Where(x => x.UserId == token.UserId);

            _dbContext.UserTokens.RemoveRange(previousTokens);  // this should be refactored

            await _dbContext.UserTokens.AddAsync(usrToken);

            int rowsInserted = await CommitAsync();

            return rowsInserted > 0;
        }
    }
}
