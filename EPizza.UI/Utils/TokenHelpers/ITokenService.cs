namespace EPizza.UI.Utils.TokenHelpers
{
    public interface ITokenService
    {
        void SetToken(string accessToken);

        void SetRefreshToken(string refreshToken);


        string GetToken();

        DateTime? GetTokenExpiry(string accessToken);

        Task<string> RefreshTokenAsync();

    }
}
