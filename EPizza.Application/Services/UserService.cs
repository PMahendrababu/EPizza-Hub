using AutoMapper;
using EPizza.Application.DTOs.Request;
using EPizza.Application.DTOs.Response;
using EPizza.Application.Interfaces;
using EPizza.Domain.Interfaces.Repository;
using EPizza.Domain.Models;

namespace EPizza.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepostiory;
        private readonly IMapper _mapper;

        public UserService(
            IUserRepository userRepostiory,
            IMapper mapper)
        {
            this._userRepostiory = userRepostiory;
            this._mapper = mapper;
        }


        public async Task<CreateUserResponseDto> CreateUserAsync(
            CreateUserRequestDto request)
        {

            // first convert normal password into hashed password
            request.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var userDomain = _mapper.Map<UserDomain>(request);

            var response = await _userRepostiory.RegisterUserAsync(userDomain);

            if (response > 0)
                return new CreateUserResponseDto
                {
                    Message = "User Registered Successfully!!!"
                };

            throw new Exception("Something went wronng!!");
        }
    }
}
