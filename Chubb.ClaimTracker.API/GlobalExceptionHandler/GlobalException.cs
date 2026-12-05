using Chubb.ClaimTracker.Business.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Chubb.ClaimTracker.API.GlobalExceptionHandler
{
    public class GlobalException : IExceptionHandler
    {
        private readonly ILogger<GlobalException> _logger;

        public GlobalException(
            ILogger<GlobalException> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, title, detail) = exception switch
            {
                BusinessValidationException => (
                    StatusCodes.Status400BadRequest,
                    "Validation Error",
                    exception.Message),

                KeyNotFoundException => (
                    StatusCodes.Status404NotFound,
                    "Claim Not Found",
                    exception.Message),

                ClaimConcurrencyException => (
                    StatusCodes.Status409Conflict,
                    "Concurrency Conflict",
                    exception.Message),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Internal Server Error",
                    "An unexpected error occurred. Please try again.")
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(
                    "Unexpected exception {ExceptionType}. " +
                    "TraceId: {TraceId}",
                    exception.GetType().Name,
                    httpContext.TraceIdentifier);
            }
            else
            {
                _logger.LogWarning(
                    "Request failed with status {StatusCode}. " +
                    "ExceptionType: {ExceptionType}. " +
                    "TraceId: {TraceId}",
                    statusCode,
                    exception.GetType().Name,
                    httpContext.TraceIdentifier);
            }

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            };

            problemDetails.Extensions["traceId"] =
                httpContext.TraceIdentifier;

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: cancellationToken);

            return true;
        }
    }
}
