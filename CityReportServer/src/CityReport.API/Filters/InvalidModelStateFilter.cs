using CityReport.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CityReport.API.Filters;

public sealed class InvalidModelStateFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            throw new BadRequestException("invalid_request");
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
