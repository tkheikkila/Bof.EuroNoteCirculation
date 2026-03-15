using App.Errors;
using FastEndpoints;
using FluentValidation.Results;

namespace Api.Extensions;

public static class HttpErrorHandlingExtensions
{
    extension<TRequest, TResult>(ResponseSender<TRequest, TResult> send) where TRequest : notnull
    {
        public async Task AppErrorAsync(AppError error, CancellationToken ct)
        {
            switch (error)
            {
                case AppError.ValidationFailure { Errors: var errors }:
                    send.ValidationFailures.AddRange(errors.SelectMany(r => r.Value.Select(v => new ValidationFailure(r.Key, v))));
                    await send.ErrorsAsync(StatusCodes.Status400BadRequest, ct);
                    break;

                case AppError.RequestCancelled:
                    await send.StatusCodeAsync(StatusCodes.Status499ClientClosedRequest, ct);
                    break;

                case AppError.DependencyTimeout:
                    await send.StatusCodeAsync(StatusCodes.Status504GatewayTimeout, ct);
                    break;

                case AppError.DependencyUnavailable or AppError.DependencyError:
                    await send.StatusCodeAsync(StatusCodes.Status502BadGateway, ct);
                    break;

                default:
                    await send.StatusCodeAsync(StatusCodes.Status500InternalServerError, ct);
                    break;
            }
        }
    }
}