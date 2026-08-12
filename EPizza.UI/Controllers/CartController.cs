using EPizza.UI.Models.Request;
using EPizza.UI.Models.Response;
using EPizza.UI.Models.ViewModels;
using EPizza.UI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace EPizza.UI.Controllers
{
    [Route("Cart")]
    public class CartController : BaseController
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CartController(IHttpClientFactory httpClientFactory)
        {
            this._httpClientFactory = httpClientFactory;
        }

        Guid CartId
        {
            get
            {
                Guid id;

                string cartId = Request.Cookies["CartId"]!;

                if (string.IsNullOrEmpty(cartId))
                {
                    id = Guid.NewGuid();
                    Response.Cookies.Append("CartId", id.ToString());
                }
                else
                {
                    id = Guid.Parse(cartId);
                }

                return id;
            }
        }



        public async Task<IActionResult> Index()
        {

            using var httpClient = _httpClientFactory.CreateClient(ApplicationConstant.EPizzaClientName);

            var cartItems =
                await httpClient.GetFromJsonAsync<ApiResponseDto<CartResponseDto>>($"api/Cart/get-cart-detail?cartId={CartId}");

            return View(cartItems.Data);
        }



        [HttpGet("AddToCart/{itemId:int}/{unitPrice:decimal}/{quantity:int}")]
        public async Task<JsonResult> AddItemsToCart(int itemId, decimal unitPrice, int quantity)
        {
            using var httpClient = _httpClientFactory.CreateClient(ApplicationConstant.EPizzaClientName);

            var cartRequest
                 = new AddToCartRequestDto
                 {
                     CartId = CartId,
                     ItemId = itemId,
                     UnitPrice = unitPrice,
                     Quantity = quantity,
                     UserId = 0
                 };

            var addItemResponse = await httpClient.PostAsJsonAsync("api/Cart/add-items", cartRequest);
            addItemResponse.EnsureSuccessStatusCode();

            var cartItemCount = GetItemCount();

            return Json(new { Count = cartItemCount });
        }



        [HttpGet("GetCartCount")]
        public async Task<JsonResult> GetCartItemCount()
        {
            var cartItemCount = GetItemCount();

            return Json(new { Count = cartItemCount });
        }


        [HttpDelete("DeleteItem/{itemId:int}")]
        public async Task<IActionResult> DeleteItem(int itemId)
        {
            using var httpClient = _httpClientFactory.CreateClient(ApplicationConstant.EPizzaClientName);

            var deleteItemRequest
                 = new DeleteItemRequestDto
                 {
                     ItemId = itemId,
                     CartId = CartId
                 };

            var deleteItemResponse = await httpClient.PutAsJsonAsync("api/Cart/delete-item", deleteItemRequest);
            deleteItemResponse.EnsureSuccessStatusCode();

            return Json(new { Deleted = true });

        }


        [HttpGet("Checkout")]
        public async Task<IActionResult> Checkout()
        {
            return View();
        }

        [HttpPost("Checkout")]
        public async Task<IActionResult> Checkout(AddressViewModel address)
        {

            if (ModelState.IsValid)
            {
                using var httpClient = _httpClientFactory.CreateClient(ApplicationConstant.EPizzaClientName);


                var cartItems =
                    await httpClient.GetFromJsonAsync<ApiResponseDto<CartResponseDto>>($"api/Cart/get-cart-detail?cartId={CartId}");



                if(cartItems is not null && cartItems.Success)
                {
                    var updateUserRequestDto
                         = new
                         {
                             CartId = CartId,
                             UserId = CurrentUser.UserId
                         };


                    var updateUserResponse
                         = await httpClient.PutAsJsonAsync("api/Cart/update-cart-user", updateUserRequestDto);

                    updateUserResponse.EnsureSuccessStatusCode();

                    TempData["Address"] = JsonConvert.SerializeObject(address);
                    TempData["CartDetails"] = JsonConvert.SerializeObject(cartItems.Data);

                    return RedirectToAction("Index", "Payment");

                }


            }

            return View();
        }


        [NonAction]
        public async Task<int> GetItemCount()
        {
            using var httpClient = _httpClientFactory.CreateClient(ApplicationConstant.EPizzaClientName);

            var itemCountResponse
                 = await httpClient.GetFromJsonAsync<ApiResponseDto<int>>($"api/Cart/get-item-count?cartId={CartId}");

            if (itemCountResponse is not null) return itemCountResponse.Data;

            return await Task.FromResult(0);
        }

    }

   
}
