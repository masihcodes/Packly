using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Packly.Models.DTOs;



namespace Packly.API.src.Middleware;

public class ExceptionHandler(ILogger<ExceptionHandler> logger, IHostEnvironment env) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted) return false;

        var (statusCode, message) = exception switch
        {
            BadHttpRequestException badReq => (badReq.StatusCode, string.IsNullOrWhiteSpace(badReq.Message) ? "Invalid request." : badReq.Message),

            ValidationException valEx => (400, string.IsNullOrWhiteSpace(valEx.Message) ? "Validation failed." : valEx.Message),

            // Map duplicate email violations to 409 Conflict.
            // DbUpdateException
            // {
            //     InnerException: PostgresException
            //     {
            //         SqlState: PostgresErrorCodes.UniqueViolation,
            //         ConstraintName: "IX_users_email"
            //     }
            // } => (StatusCodes.Status409Conflict, "Email is already in use."),

            _ => (500, env.IsDevelopment() ? exception.Message : "An unexpected error occurred while processing the request.")
        };

        if (statusCode >= 500)
            logger.LogError(exception, "Unhandled exception on {Path}.", httpContext.Request.Path);
        else
            logger.LogWarning(exception, "Client error ({StatusCode}) on {Path}.", statusCode, httpContext.Request.Path);


        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/json";
        await httpContext.Response.WriteAsJsonAsync(new ErrResDto { Message = message }, cancellationToken);

        return true; // error handled
    }
}