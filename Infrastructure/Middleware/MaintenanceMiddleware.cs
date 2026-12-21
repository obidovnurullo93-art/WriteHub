using Microsoft.AspNetCore.Http;


namespace Infrastructure.Middleware
{
    public class MaintenanceMiddleware
    {
        private readonly RequestDelegate _next;

        public MaintenanceMiddleware(RequestDelegate next)
        {
            _next = next;
        }


        public async Task InvokeAsync(HttpContext context)
        {
            bool isMaintenance = true;

            if (isMaintenance)
            {
                context.Response.StatusCode = 503;

                await context.Response.WriteAsJsonAsync(new
                {
                    message = "Service is temporarily unavailable"
                });

                return;

            }
       
                await _next(context);
  
        }

    }
}
