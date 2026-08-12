using EPizza.UI.Models;
using EPizza.UI.Models.Response;
using EPizza.UI.Utils;
using EPizza.UI.Utils.TokenHelpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Threading.Tasks;

namespace EPizza.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            this._httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {

            var httpClient =
                _httpClientFactory.CreateClient(ApplicationConstant.EPizzaClientName);

            var response
                 = await httpClient.GetFromJsonAsync<ApiResponseDto<IEnumerable<ItemReponseDto>>>("api/Item");

            return View(response.Data);
        }

        [Authorize]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
