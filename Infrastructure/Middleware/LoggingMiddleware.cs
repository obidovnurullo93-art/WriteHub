using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Infrastructure.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);

        private readonly ILogger<LoggingMiddleware> _logger;  
        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _logger = logger;
            _next = next; 
        }


        //Вызываем логги
        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            LogConsole(context);


            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation("Responce: {StatusCode}. Elapsed: {Elapsed} ms ", context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
                await LogFile(context);
            }

         


        }


        //Выводим логги в консоль. 
        private void LogConsole(HttpContext context)
        {

             _logger.LogInformation(
             "Incoming request: {Method} {Path}",
             context.Request.Method,
             context.Request.Path);

        }


        //Добавляем логги в файл
        private async Task LogFile(HttpContext context)
        {
            string logMessage =
                $"[{DateTime.Now}] " +
                $"{context.Request.Method} " +
                $"Status: {context.Response.StatusCode}";

            string logFilePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Logs",
                "RequestLog.txt");

            string? directory = Path.GetDirectoryName(logFilePath);

            if (directory != null)
            {
                Directory.CreateDirectory(directory);
            }

            await _semaphore.WaitAsync();

            try
            {
                await File.AppendAllLinesAsync(logFilePath, new[] { logMessage });
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}
