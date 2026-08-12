using EPizza.UI.Models.Response;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;

namespace EPizza.UI.Utils.TokenHelpers
{
    public class TokenService : ITokenService
    {
        private readonly IHttpContextAccessor _contextAccessor;

        private readonly IHttpClientFactory _httpClientFactory;

        public TokenService(IHttpContextAccessor contextAccessor, IHttpClientFactory httpClientFactory)
        {
            this._contextAccessor = contextAccessor;
            _httpClientFactory = httpClientFactory;
        }

        public string GetToken()
        {
            if (_contextAccessor.HttpContext != null)
            {
                return _contextAccessor.HttpContext.Request.Cookies["AccessToken"]!;
            }

            throw new Exception("Access Token Not Found");
        }

        public DateTime? GetTokenExpiry(string accessToken)
        {

            var handler = new JwtSecurityTokenHandler();
            var jwtTokenDetails
                 = handler.ReadJwtToken(accessToken);

            var expiry = jwtTokenDetails.Payload.Expiration;

            if (expiry.HasValue)
            {
                return DateTimeOffset.FromUnixTimeSeconds(expiry.Value).UtcDateTime;
            }
            return null;
        }

        public void SetToken(string accessToken)
        {
            if(_contextAccessor.HttpContext != null)
            {
                _contextAccessor.HttpContext.Response.Cookies.Append("AccessToken",
                    accessToken,
                    new CookieOptions
                    {
                        Expires = DateTime.Now.AddMinutes(30)
                    });
            }
        }

        public void SetRefreshToken(string token)
        {
            if (_contextAccessor.HttpContext != null)
            {
                _contextAccessor.HttpContext.Response.Cookies.Append("RefreshToken",
                    token,
                    new CookieOptions
                    {
                        Expires = DateTime.Now.AddMinutes(60)
                    });
            }
        }

        public async Task<string> RefreshTokenAsync()
        {
            var client = _httpClientFactory.CreateClient(ApplicationConstant.EPizzaClientName);

            var request = new TokenResponseDto
            {
                AccessToken = GetToken(),
                RefreshToken = GetRefreshToken()
            };

            var tokenReponse =
                await client.PostAsJsonAsync<TokenResponseDto>($"api/token/refresh", request);

            tokenReponse.EnsureSuccessStatusCode();

            var result = await tokenReponse.Content.ReadFromJsonAsync<ApiResponseDto<TokenResponseDto>>();

            SetToken(result.Data.AccessToken);
            SetRefreshToken(result.Data.RefreshToken);

            return result.Data.AccessToken;

        }

        public string GetRefreshToken()
        {
            if (_contextAccessor.HttpContext != null)
            {
                return _contextAccessor.HttpContext.Request.Cookies["RefreshToken"]!;
            }
            throw new Exception("Access Token could not be found.");
        }

    }
}
