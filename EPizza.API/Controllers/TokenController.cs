using Azure;
using EPizza.Application.DTOs.Response;
using EPizza.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EPizza.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TokenController : ControllerBase
    {
        private readonly ITokenService tokenService;

        public TokenController(ITokenService tokenService)
        {
            this.tokenService = tokenService;
        }


        [HttpGet]
        [Route("{userName}/{password}")]
        [ProducesResponseType(typeof(ApiResponseDto<TokenResponseDto>), 200)]
        public async Task<IActionResult> Get(string userName, string password)
        {

            var response = await this.tokenService.GenerateTokenAsync(userName, password);
            return Ok(response);
        }

        [HttpPost]
        [Route("refresh")]
        [ProducesResponseType(typeof(ApiResponseDto<TokenResponseDto>), 200)]
        public async Task<IActionResult> Get(RefreshTokenRequestDto refresh)
        {
            var tokenDetails = await tokenService.GenerateRefreshTokenAsync(refresh);
            return Ok(tokenDetails);
        }

    }
}
