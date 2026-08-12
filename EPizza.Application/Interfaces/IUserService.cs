using EPizza.Application.DTOs.Request;
using EPizza.Application.DTOs.Response;

namespace EPizza.Application.Interfaces
{
    public interface IUserService
    {
        Task<CreateUserResponseDto> CreateUserAsync(CreateUserRequestDto request);
    }
}
