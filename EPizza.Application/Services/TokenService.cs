using AutoMapper;
using EPizza.Application.DTOs.Response;
using EPizza.Application.Exceptions;
using EPizza.Application.Interfaces;
using EPizza.Application.OptionModels;
using EPizza.Domain.Interfaces.Repository;
using EPizza.Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Mail;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;

namespace EPizza.Application.Services
{
    public class TokenService : ITokenService
    {
        private readonly ITokenRepository _tokenRepository;
        private readonly IConfiguration configuration;
        private readonly JwtOptions jwtConfiguration;
        private readonly IUserRepository _userRepository;

        public TokenService(ITokenRepository tokenRepository,
            IOptions<JwtOptions> options,
            IConfiguration configuration,
            IUserRepository userRepository)
        {
            this._tokenRepository = tokenRepository;
            this.configuration = configuration;
            this.jwtConfiguration = options.Value;
            _userRepository = userRepository;
        }


        public async Task<TokenResponseDto> GenerateTokenAsync(
            string userName, string password)
        {

            var userDetails =
                await _tokenRepository.GetUserDetails(userName);

            if (userDetails is null)
                throw new InvalidUserException("Email Address doesn't exist");

            if (IsPasswordInValid(password, userDetails.Password))
                throw new InvalidUserException("Password is in Valid");

            return await GenerateTokenAsync(userDetails);
        }


        private async Task<TokenResponseDto> GenerateTokenAsync(
            UserDomain userDomain)
        {

            //var secret = configuration.GetSection("Jwt:Secret");

            var secretKey =
                jwtConfiguration.Secret;

            var securityKey
                 = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var credentials
                 = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);


            var tokenDescriptor
                 = new SecurityTokenDescriptor
                 {
                     Subject = new System.Security.Claims.ClaimsIdentity([
                           new Claim(ClaimTypes.Name,userDomain.Name),
                           new Claim(ClaimTypes.Email,userDomain.Email),
                           new Claim("UserId", userDomain.Id.ToString()),
                           new Claim("IsAdmin","true")
                         ]),
                     Expires = DateTime.UtcNow.AddMinutes(jwtConfiguration.TokenExpiryInMinutes),
                     Issuer = jwtConfiguration.Issuer,
                     Audience = jwtConfiguration.Audience,
                     SigningCredentials = credentials
                 };

            var tokenHandler
                = new JsonWebTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor); /// jwt

            var refreshToken = GenerateRefreshToken();


            _ = _tokenRepository.PersistRefreshToken(new UserTokenDomain()
            {
                AccessToken = token,
                RefreshToken = refreshToken,
                RefreshTokenExpiry = DateTime.UtcNow.AddDays(jwtConfiguration.RefreshTokenExpiryInDays),
                UserId = userDomain.Id,
            });



            return new TokenResponseDto()
            {
                AccessToken = token,
                RefreshToken = refreshToken
            };
        }



        private string GenerateRefreshToken()
        {

            var refreshToken =
                Guid.NewGuid() + " " + Guid.NewGuid().ToString();


            return Base64UrlEncoder.Encode(refreshToken);
        }


        private bool IsPasswordInValid(string userPassword, string databaseSavedPassword)
            => !BCrypt.Net.BCrypt.Verify(userPassword, databaseSavedPassword);

        public async Task<TokenResponseDto> GenerateRefreshTokenAsync(
            RefreshTokenRequestDto tokenRequestDto)
        {
            var claimPrincipal = GetTokenPrincipal(tokenRequestDto.AccessToken);

            if (claimPrincipal == null)
                throw new Exception("Access token is invalid");

            var userId = Convert.ToInt32(claimPrincipal.Claims.FirstOrDefault(x => x.Type == "UserId")!.Value);

            await ValidatePreviousToken(claimPrincipal, tokenRequestDto, userId);

            var userDetails = await _userRepository.GetUserAsync(Convert.ToInt32(userId));

            return await GenerateTokenAsync(userDetails);

        }


        private ClaimsPrincipal? GetTokenPrincipal(string accessToken)
        {
            var tokenHandler
                 = new JwtSecurityTokenHandler();

            var key= Encoding.UTF8.GetBytes(jwtConfiguration.Secret);

            var tokenValidationParamer
                 = new TokenValidationParameters()
                 {
                     IssuerSigningKey = new SymmetricSecurityKey(key),
                     ValidIssuer = jwtConfiguration.Issuer,
                     ValidAudience = jwtConfiguration.Audience,
                     ValidateAudience = true,
                     ValidateIssuer = true,
                     ValidateLifetime = false, // false
                     ValidateIssuerSigningKey = true
                 };

            return tokenHandler.ValidateToken(accessToken, tokenValidationParamer, out _); // throw error if token is not correct
        }

        private async Task ValidatePreviousToken(ClaimsPrincipal claimsPrincipal,
           RefreshTokenRequestDto requestDto, int userId)
        {
            var userTokenDomain
                 = await _tokenRepository.GetUserTokenAsync(userId);

            if (userTokenDomain == null
                || userTokenDomain.RefreshToken != requestDto.RefreshToken
                || userTokenDomain.AccessToken != requestDto.AccessToken
                || userTokenDomain.RefreshTokenExpiry < DateTime.UtcNow)
            {
                throw new Exception("Invalid Refresh Token");
            }

        }
    }
}
//