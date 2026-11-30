using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Cqrs;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CityReport.Application.Common.Cqrs;

internal sealed class RequestExecutor<TRequest, TResult> : RequestExecutorBase<TResult>
    where TRequest : IRequest<TResult>
{
    public override async Task<TResult> ExecuteAsync(IRequest<TResult> request, IServiceProvider services, CancellationToken cancellationToken)
    {
        var typed = (TRequest)request;
        var errors = new Dictionary<string, List<string>>();

        foreach (var validator in services.GetServices<IValidator<TRequest>>())
        {
            var result = await validator.ValidateAsync(typed, cancellationToken);
            foreach (var failure in result.Errors)
            {
                var key = ToCamelPath(failure.PropertyName);
                if (!errors.TryGetValue(key, out var list))
                {
                    list = [];
                    errors[key] = list;
                }

                var code = string.IsNullOrWhiteSpace(failure.ErrorCode) ? "invalid" : failure.ErrorCode;
                if (!list.Contains(code))
                {
                    list.Add(code);
                }
            }
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray()));
        }

        var handler = services.GetRequiredService<IRequestHandler<TRequest, TResult>>();
        return await handler.HandleAsync(typed, cancellationToken);
    }

    private static string ToCamelPath(string path)
    {
        var segments = path.Split('.');
        for (var i = 0; i < segments.Length; i++)
        {
            var segment = segments[i];
            if (segment.Length > 0)
            {
                segments[i] = char.ToLowerInvariant(segment[0]) + segment[1..];
            }
        }

        return string.Join('.', segments);
    }
}
