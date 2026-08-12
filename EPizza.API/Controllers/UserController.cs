using EPizza.Application.DTOs.Request;
using EPizza.Application.DTOs.Response;
using EPizza.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EPizza.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            this._userService = userService;
        }


        [HttpPost]
        [ProducesResponseType(typeof(CreateUserResponseDto), 200)]
        public async Task<IActionResult> Post(CreateUserRequestDto request)
        {
            if (ModelState.IsValid)
            {
                var response = await _userService.CreateUserAsync(request);
                return Ok(response);
            }

            return BadRequest(ModelState.ErrorCount);  // validation 
        }

    }
}
