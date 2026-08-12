namespace EPizza.Application.DTOs.Response
{
    public class TokenResponseDto
    {
        public string AccessToken { get; set; } = default!;

        public string RefreshToken {  get; set; } = default!;

    }

    public class RefreshTokenRequestDto
    {
        public string AccessToken { get; set; } = default!;

        public string RefreshToken { get; set; } = default!;

    }
}
