using EPizza.Application.DTOs.Request;
using EPizza.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EPizza.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            this.paymentService = paymentService;
        }


        [HttpPost]
        [Route("makePayment")]
        public async Task<IActionResult> Post([FromBody] PaymentRequestDto requestDto)
        {
            var reponse =
              await paymentService.CapturePaymentDetailsAsync(requestDto);

            return Ok(reponse);
        }

    }
}
