using Microsoft.Extensions.DependencyInjection;
using System.Web.Http.ExceptionHandling;
using Microsoft.AspNetCore.Diagnostics;
using System.Net;
using System.Text.Json;
using CRM_V5_API.Models;

namespace CRM_V5_API.ExceptionHandler
{
    public class GlobalExceptionHandling
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandling> logger;
        public GlobalExceptionHandling(ILogger<GlobalExceptionHandling> logger , RequestDelegate next)
        {
            this.logger = logger;
            _next = next;
        }
        public async Task Invoke(HttpContext context)
        {
            try
            {   
                await _next(context);
            }
            catch (Exception ex)
            {
                // Log the exception
                logger.LogError($"Exception: {ex}");

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                var response = JsonSerializer.Serialize(new { error = ConstantMessages.GENERIC_ERROR } );
                await context.Response.WriteAsync(response);
            }
        }

    }
    public static class GlobalExceptionHandlerMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandlerMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<GlobalExceptionHandling>();
        }
    }
}
