using Azure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Sportify.Application.Bases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Application.Middleware
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;

        public ErrorHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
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
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An unhandled exception has occurred: {ex.Message}");
                await HandleExceptionAsync(context, ex);
            }
        }
        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = new object();

            switch (exception)
            {
                case ArgumentNullException argNullEx:
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                   response = Bases.Response<object>.BadRequest($"Argument cannot be null: {argNullEx.ParamName}");
                    break;

                case ArgumentException argEx:
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    response = Bases.Response<object>.BadRequest($"Invalid argument: {argEx.Message}");
                    break;

                case UnauthorizedAccessException unAuthEx:
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    response = Bases.Response<object>.Unauthorized("You are not authorized to perform this action.");
                    break;

                case KeyNotFoundException keyNotFoundEx:
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    response = Bases.Response<object>.NotFound($"Resource not found: {keyNotFoundEx.Message}");
                    break;

                case InvalidOperationException invalidOpEx:
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    response = Bases.Response<object>.BadRequest($"Invalid operation: {invalidOpEx.Message}");
                    break;

                case FluentValidation.ValidationException validationEx:
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    var errors = string.Join("; ", validationEx.Errors.Select(e => e.ErrorMessage));
                    response = Bases.Response<object>.BadRequest($"Validation error: {errors}");
                    break;

                default:
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    response = Bases.Response<object>.BadRequest("An internal server error occurred. Please try again later.");
                    break;
            }

            return context.Response.WriteAsJsonAsync(response);
        }
    }

    public static class ExceptionHandlerExtensions
    {
        public static IApplicationBuilder UseExceptionHandler(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionHandlerMiddleware>();
        }
    }
}
    