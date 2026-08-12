using EPizza.UI.Models.Request;
using EPizza.UI.Models.Response;
using EPizza.UI.Models.ViewModels;
using EPizza.UI.RazorPay;
using EPizza.UI.Utils;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;

namespace EPizza.UI.Controllers
{
    public class PaymentController : BaseController
    {
        private readonly IRazorPayService razorPayService;
        private readonly IConfiguration configuration;
        private readonly IHttpClientFactory _clientFactory;

        public PaymentController(IRazorPayService razorPayService, 
            IConfiguration configuration,
            IHttpClientFactory clientFactory)
        {
            this.razorPayService = razorPayService;
            this.configuration = configuration;
            _clientFactory = clientFactory;
        }


        public async Task<IActionResult> Index()
        {
            PaymentViewModel viewModel
                   = new PaymentViewModel();

            CartResponseDto cartDetails
                 = JsonConvert.DeserializeObject<CartResponseDto>(TempData.Peek("CartDetails")!.ToString()!)!;

            if (cartDetails != null)
            {
                viewModel.RazorPayKey = configuration["RazorPay:Key"]!;
                viewModel.Currency = "INR";
                viewModel.GrantTotal = cartDetails.GrantTotal;
                viewModel.CartDetails = cartDetails;
                viewModel.Receipt = Guid.NewGuid().ToString();

                viewModel.OrderId = razorPayService.CreateOrder(cartDetails.GrantTotal * 100, "INR", viewModel.Receipt);
            }

            return View(viewModel); 
        }

        public async Task<IActionResult> Status(IFormCollection forms)
        {
            string paymentId = forms["rzp_paymentid"]!;
            string orderId = forms["rzp_orderid"]!;
            string signature = forms["rzp_signature"]!;
            string currency = forms["Currency"]!;
            string transactionId = forms["Receipt"]!;


            bool isSignatureVerified = razorPayService.VerifySignature(signature, orderId, paymentId);

            if (isSignatureVerified)
            {
                var paymentDetails = razorPayService.GetPayment(paymentId);
                string status = paymentDetails["status"]; // razor pay documentation

                var request = 
                    GetPaymentRequest(currency, paymentId, transactionId, status, orderId);

                var client = _clientFactory.CreateClient(ApplicationConstant.EPizzaClientName);

                var jsonRequest = JsonConvert.SerializeObject(request, Formatting.Indented);

                var response = await client.PostAsJsonAsync("api/Payment/makePayment", request);

                response.EnsureSuccessStatusCode();
                Response.Cookies.Delete("CartId");
           
                TempData.Remove("Address");

                TempData["Address"] = JsonConvert.SerializeObject(request);
                return RedirectToAction("Receipt", new { paymentId = paymentId, status = status });
            }
            return View();
        }


        public IActionResult Receipt()
        {
            MakePaymentRequestModelDto paymentModel = JsonConvert.DeserializeObject<MakePaymentRequestModelDto>(TempData.Peek("CartDetails")!.ToString()!)!;

            if (paymentModel != null)
            {
                ReceiptViewModel receiptViewModel = new ReceiptViewModel()
                {
                    CartId = paymentModel.CartId,
                    CreatedDate = DateTime.UtcNow,
                    Currency = paymentModel.Currency,
                    Email = paymentModel.Email,
                    GrandTotal = paymentModel.GrandTotal,
                    Id = paymentModel.PaymentId,
                    Status = paymentModel.Status,
                    Tax = paymentModel.Tax,
                    Total = paymentModel.Total,
                    TransactionId = paymentModel.TransactionId,
                    UserId = paymentModel.UserId
                };
                TempData.Remove("CartDetails");
                TempData.Remove("PaymentDetails");

                return View(receiptViewModel);
            }

            return View();
        }

        private MakePaymentRequestModelDto GetPaymentRequest(
           string currency, string paymentId, string transactionId, string status, string orderId)
        {
            CartResponseDto cartDetails
                = JsonConvert.DeserializeObject<CartResponseDto>(TempData["CartDetails"].ToString())!;

            AddressViewModel addressViewModel
                = JsonConvert.DeserializeObject<AddressViewModel>(TempData["Address"].ToString())!;

            return new MakePaymentRequestModelDto
            {
                CartId = Guid.Parse(Request.Cookies["CartId"]!)!,
                Total = cartDetails.Total,
                Currency = currency,
                PaymentId = paymentId,
                TransactionId = transactionId,
                Email = CurrentUser!.Email,
                GrandTotal = cartDetails.GrantTotal,
                UserId = CurrentUser.UserId,
                Status = status,
                Tax = cartDetails.Tax,
                Order = new OrderRequestDto()
                {
                    City = addressViewModel.City,
                    Locality = addressViewModel.Locality,
                    OrderId = orderId,
                    PhoneNumber = CurrentUser.PhoneNumber ?? "8989589658", // hardcoded as of now
                    Street = addressViewModel.Street,
                    ZipCode = addressViewModel.ZipCode,
                    OrderItems = GetOrderItems(cartDetails.CartItems)
                }
            };
        }

        private List<OrderItemsRequestDto> GetOrderItems(
            List<CartItemsResponseDto> items)
        {
            List<OrderItemsRequestDto> orderItems = [];

            items.ForEach(x => orderItems.Add(new OrderItemsRequestDto()
            {
                ItemId = x.ItemId,
                Quantity = x.Quantity,
                Total = x.ItemTotal,
                UnitPrice = x.UnitPrice
            }));


            return orderItems;
        }
    }
}
