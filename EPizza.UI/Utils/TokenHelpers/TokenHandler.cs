
using System.Net;

namespace EPizza.UI.Utils.TokenHelpers
{
    public class TokenHandler : DelegatingHandler
    {
        private readonly ITokenService _tokenService;

        public TokenHandler(ITokenService tokenService)
        {
            this._tokenService = tokenService;
        }


        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var accessToken = _tokenService.GetToken();

            if (accessToken != null && request.RequestUri.AbsolutePath != "/api/token/refresh")
            {
                var tokenExpiryTime = _tokenService.GetTokenExpiry(accessToken);

                if (tokenExpiryTime.Value <= DateTime.UtcNow.AddMinutes(2))
                {
                    accessToken = await _tokenService.RefreshTokenAsync();
                }
                request.Headers.Add("Authorization", $"Bearer {accessToken}");
            }


            return await base.SendAsync(request, cancellationToken);
        }
    }
}
