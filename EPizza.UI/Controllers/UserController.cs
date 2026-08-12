using EPizza.UI.Models.Response;
using EPizza.UI.Models.ViewModels;
using EPizza.UI.Utils;
using EPizza.UI.Utils.TokenHelpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EPizza.UI.Controllers
{
    public class UserController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ITokenService _tokenService;

        public UserController(IHttpClientFactory httpClientFactory,
            ITokenService tokenService)
        {
            this._httpClientFactory = httpClientFactory;
            this._tokenService = tokenService;
        }


        [HttpGet]
        public async Task<IActionResult> Register()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserViewModel registerUser)
        {
            if (ModelState.IsValid)
            {

                HttpClient client =
                    _httpClientFactory.CreateClient(ApplicationConstant.EPizzaClientName);

                var response =
                    await client.PostAsJsonAsync<RegisterUserViewModel>("api/User", registerUser);

                response.EnsureSuccessStatusCode();

                // proceed further
            }

            return View(registerUser);
        }



        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel request)
        {
            if(ModelState.IsValid)
            {

                HttpClient client =
                    _httpClientFactory.CreateClient(ApplicationConstant.EPizzaClientName);


                var loginUserResponse
                     = await client.GetFromJsonAsync<ApiResponseDto<TokenResponseDto>>($"api/Token/{request.UserName}/{request.Password}");

                if(loginUserResponse != null 
                    && loginUserResponse.Success)
                {
                    _tokenService.SetToken(loginUserResponse.Data.AccessToken);
                    _tokenService.SetRefreshToken(loginUserResponse.Data.RefreshToken);

                    var claimList
                         = await ProcessToken(loginUserResponse.Data.AccessToken);

                    var isAdmin
                         = Convert.ToBoolean(claimList.FirstOrDefault(x => x.Type.StartsWith("IsAdmin"))!.Value);

                    if (isAdmin)
                    {
                        // diffrent area
                    }
                    else
                    {
                        // diffrent area
                    }

                    return RedirectToAction("Index", "Home");

                }

                // throw 401 or invalid password message to end user

            }
            return View(request);
        }

        [HttpGet]
        public IActionResult Logout()
        {
            // delete token from cookies

            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "User");
        }


        private async Task<List<Claim>> ProcessToken(string accessToken)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDetails
                 = tokenHandler.ReadToken(accessToken) as JwtSecurityToken;

            List<Claim> claimList
                 = new();


            if (tokenDetails.Claims != null)
            {
                foreach (var claim in tokenDetails.Claims)
                {
                    claimList.Add(new Claim(claim.Type, claim.Value));
                }
            }

            await GenerateTicket(claimList);

            return claimList;
        }


        private async Task GenerateTicket(List<Claim> claims)
        {
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties()
                {
                    IsPersistent = false,
                    ExpiresUtc = DateTime.UtcNow.AddMinutes(30)
                });
        }
    }
}
