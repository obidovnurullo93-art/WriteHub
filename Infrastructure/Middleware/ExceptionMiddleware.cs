using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {

            try
            {
                await _next(context);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Произошла непредвидиная ошибка");

                if (context.Response.HasStarted)
                {
                    throw;
                }

                context.Response.Clear();

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                // Указываем, что ответ будет в формате JSON
                context.Response.ContentType = "application/json";

                // Отправляем JSON клиенту
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "Внутренняя ошибка сервера"
                });
            }
        }


    }
}
