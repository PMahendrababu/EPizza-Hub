using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Application.DTOs.Response
{
    public class ApiResponseDto<T> where T : class
    {
        public bool Success { get; set; }

        public string Message { get; set; } = default!;

        public T Data { get; set; }

        public ApiResponseDto(bool success, T data, string message)
        {
            Success = success;  
            Data = data;
            Message = message;  
        }
    }
}
