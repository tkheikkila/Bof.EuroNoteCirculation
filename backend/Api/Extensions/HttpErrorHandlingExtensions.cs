using App.Errors;
using FastEndpoints;
using System.Text.Json;

namespace Api.Extensions;

public static class HttpErrorHandlingExtensions
{
    extension<TRequest, TResult>(ResponseSender<TRequest, TResult> send) where TRequest : notnull
    {
        public async Task HandleHttpErrorAsync(AppError error, HttpContext httpContext, CancellationToken ct)
        {
            switch (error)
            {
                case AppError.ValidationFailure { Errors: var errors }:
                    var problem = new
                    {
                        type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                        title = "Validation error.",
                        status = StatusCodes.Status400BadRequest,
                        errors
                    };
                    var json = JsonSerializer.Serialize(problem, JsonSerializerOptions.Web);
                    await httpContext.Response.SendStringAsync(json, StatusCodes.Status400BadRequest, "application/problem+json", ct);
                    break;

                case AppError.RequestCancelled:
                    await send.StatusCodeAsync(StatusCodes.Status499ClientClosedRequest, ct);
                    break;

                case AppError.DependencyTimeout:
                    await send.StatusCodeAsync(StatusCodes.Status504GatewayTimeout, ct);
                    break;

                case AppError.DependencyError:
                default:
                    await send.StatusCodeAsync(StatusCodes.Status502BadGateway, ct);
                    break;
            }
        }
    }
}