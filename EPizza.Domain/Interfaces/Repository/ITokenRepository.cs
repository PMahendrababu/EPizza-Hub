using EPizza.Domain.Models;

namespace EPizza.Domain.Interfaces.Repository
{
    public interface ITokenRepository
    {
        Task<UserDomain> GetUserDetails(string userName);

        Task<bool> PersistRefreshToken(UserTokenDomain userToken);

        Task<UserTokenDomain> GetUserTokenAsync(int userId);
    }
}
