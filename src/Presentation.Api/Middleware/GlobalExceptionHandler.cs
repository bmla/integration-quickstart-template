using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
  public async ValueTask<bool> TryHandleAsync(
      HttpContext httpContext,
      Exception exception,
      CancellationToken cancellationToken)
  {
    var traceId = httpContext.TraceIdentifier;

    logger.LogError(exception, "An unhandled exception occurred: {Message}", traceId, exception.Message);

    var problemDetails = exception switch
    {
      ValidationException fluentException => new ProblemDetails
      {
        Status = StatusCodes.Status400BadRequest,
        Title = "Validation Error",
        Detail = "One or more validation failures occurred.",
        Extensions = {
          ["traceId"] = traceId,
          ["errors"] = fluentException.Errors.Select(e => e.ErrorMessage)
        }
      },
      _ => new ProblemDetails
      {
        Status = StatusCodes.Status500InternalServerError,
        Title = "Server Error",
        Detail = "An unexpected error occurred on the server.",
        Extensions = { ["traceId"] = traceId }
      }
    };

    httpContext.Response.StatusCode = problemDetails.Status.Value;
    await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

    return true; // Indicates the exception has been handled
  }
}
