using EPizza.Application.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Application.Interfaces
{
    public interface IPaymentService
    {

        Task<string> CapturePaymentDetailsAsync(PaymentRequestDto requestDto);
    }
}
