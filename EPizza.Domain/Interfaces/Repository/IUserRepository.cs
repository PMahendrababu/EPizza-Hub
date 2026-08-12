using EPizza.Domain.Models;


namespace EPizza.Domain.Interfaces.Repository
{
    public interface IUserRepository
    {
        Task<int> RegisterUserAsync(UserDomain userDomain);

        Task<UserDomain> GetUserAsync(int id);
    }
}
