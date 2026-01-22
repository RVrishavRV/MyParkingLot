using System.Net;
using System.Text.Json;
using ParkingLot.Api.Models;

namespace ParkingLot.Api.Middleware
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
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            HttpStatusCode statusCode;
            ApiErrorResponse response;

            switch (ex)
            {
                case ArgumentException:
                    statusCode = HttpStatusCode.BadRequest;
                    response = new ApiErrorResponse
                    {
                        ErrorCode = "INVALID_INPUT",
                        Message = ex.Message
                    };
                    break;

                case InvalidOperationException:
                    statusCode = HttpStatusCode.Conflict;
                    response = new ApiErrorResponse
                    {
                        ErrorCode = "INVALID_OPERATION",
                        Message = ex.Message
                    };
                    break;

                case KeyNotFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    response = new ApiErrorResponse
                    {
                        ErrorCode = "NOT_FOUND",
                        Message = ex.Message
                    };
                    break;

                default:
                    statusCode = HttpStatusCode.InternalServerError;
                    response = new ApiErrorResponse
                    {
                        ErrorCode = "SERVER_ERROR",
                        Message = "An unexpected error occurred"
                    };
                    break;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            return context.Response.WriteAsync(
                JsonSerializer.Serialize(response)
            );
        }
    }
}
