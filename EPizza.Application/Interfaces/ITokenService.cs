using EPizza.Application.DTOs.Response;

namespace EPizza.Application.Interfaces
{
    public interface ITokenService
    {
        Task<TokenResponseDto> GenerateTokenAsync(string userName, string password);
        Task<TokenResponseDto> GenerateRefreshTokenAsync(RefreshTokenRequestDto tokenRequestDto);
    }
}
