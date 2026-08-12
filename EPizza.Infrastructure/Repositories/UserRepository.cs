using AutoMapper;
using EPizza.Domain.Interfaces.Repository;
using EPizza.Domain.Models;
using EPizza.Infrastructure.Entities;



namespace EPizza.Infrastructure.Repositories
{
    public class UserRepository : BaseRepository, IUserRepository
    {
        public UserRepository(
            EPizzaDbContext dbContext,
            IMapper mapper) : base(dbContext, mapper)
        {
        }

        public async Task<UserDomain> GetUserAsync(int id)
        {
            var userDetails
                 = await _dbContext.Users.FindAsync(id);    

            return _mapper.Map<UserDomain>(userDetails);
        }

        public async Task<int> RegisterUserAsync(UserDomain userDomain)
        {
            var user = _mapper.Map<User>(userDomain);  // convert to User Entity

            var userRoles = _dbContext.UserRoles.FirstOrDefault(x => x.Role.Name == "User");

            user.UserRoles.Add(new UserRole()
            {
                RoleId = userRoles.RoleId
            });  

            var result = _dbContext.Users.AddAsync(user);

            int rowsInserted = await CommitAsync();

            return rowsInserted;
        }
    }
}
