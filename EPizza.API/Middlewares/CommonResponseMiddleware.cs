using EPizza.Application.DTOs.Response;
using EPizza.Application.Exceptions;
using System.Linq.Expressions;
using System.Text.Json;



// 1. Logging Middleware
// 2. Common Exception Handling  -- log this exception in file
// 3. Region Middleware  - EU --- diff, US -- diff
namespace EPizza.API.Middlewares
{
    public class CommonResponseMiddleware
    {
        private readonly RequestDelegate _next;

        public CommonResponseMiddleware(RequestDelegate next)
        {
            this._next = next;
        }


        public async Task Invoke(HttpContext context)
        {
            using var memoryStream
                 = new MemoryStream();
            var originalBody = context.Response.Body;
            try
            {
                context.Response.Body
                     = memoryStream;

                await _next(context);  // hit my controller
            }
            catch(InvalidUserException ex)
            {
                // reppoinse --- ??

            }
            catch (Exception ex)
            {
                throw;
            }

            if (context.Response.ContentType != null &&
                context.Response.ContentType.Contains("application/json")
                && context.Response.StatusCode >= 200 && context.Response.StatusCode <=299)
            {
                memoryStream.Seek(0, SeekOrigin.Begin); 

                var responseBody
                     = await new StreamReader(memoryStream).ReadToEndAsync();

                // modify the response

                var returnObject
                     = new ApiResponseDto<object>(
                         success: true,
                         data: JsonSerializer.Deserialize<object>(responseBody)!,
                         message: "Records Fetched Successfully!!!"  // succes
                         );
                     
                 var jsonResponse
                     = JsonSerializer.Serialize(returnObject);
                context.Response.Body = originalBody;

                await context.Response.WriteAsync(jsonResponse);    
            }
        }
    }
}
