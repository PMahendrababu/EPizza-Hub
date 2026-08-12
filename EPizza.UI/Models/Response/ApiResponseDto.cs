namespace EPizza.UI.Models.Response
{
    public class ApiResponseDto<T>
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
