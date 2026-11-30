using System.Globalization;
using CityReport.Application.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CityReport.API.Http;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        int status;
        string code;
        IReadOnlyDictionary<string, string[]>? errors = null;
        int? retryAfter = null;

        switch (exception)
        {
            case RequestValidationException validation:
                status = validation.StatusCode;
                code = validation.Code;
                errors = validation.Errors;
                break;
            case TooManyRequestsException tooMany:
                status = tooMany.StatusCode;
                code = tooMany.Code;
                retryAfter = tooMany.RetryAfterSeconds;
                break;
            case AppException app:
                status = app.StatusCode;
                code = app.Code;
                if (status >= 500)
                {
                    logger.LogError(exception, "Dependency failure: {Code}", code);
                }

                break;
            case OperationCanceledException when httpContext.RequestAborted.IsCancellationRequested:
                httpContext.Response.StatusCode = 499;
                return true;
            default:
                logger.LogError(exception, "Unhandled exception");
                status = StatusCodes.Status500InternalServerError;
                code = "internal_error";
                break;
        }

        httpContext.Response.StatusCode = status;
        var problem = new ProblemDetails { Status = status };
        problem.Extensions["code"] = code;

        if (errors is not null)
        {
            problem.Extensions["errors"] = errors;
        }

        if (retryAfter is { } seconds)
        {
            httpContext.Response.Headers.RetryAfter = seconds.ToString(CultureInfo.InvariantCulture);
            problem.Extensions["retryAfterSeconds"] = seconds;
        }

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });
    }
}
