using System.Text.Json.Serialization;
using Api.Extensions;
using App.Queries;
using FastEndpoints;
using MediatR;

namespace Api.Endpoints;

public static class GetExchangeRates
{
    public sealed record Response
    {
        [JsonPropertyName("eurExchangeRates")]
        public IEnumerable<EurRate> EurExchangeRates { get; init; } = [];
    }

    public sealed record EurRate
    {
        public required string Currency { get; set; }
        public required decimal Rate { get; set; }
        public required Dictionary<string, string> LocalizedNames { get; set; }
    }

    public sealed class Endpoint(IMediator mediator) : EndpointWithoutRequest<Response>
    {
        public override void Configure()
        {
            Get("/fx");
            AllowAnonymous();
            // The exchange rates are updated once a day, so caching for 1 hour is sufficient to reduce the load on the API without serving stale data.
            ResponseCache(durationSeconds: (int)TimeSpan.FromHours(1).TotalSeconds);
        }
        public override async Task HandleAsync(CancellationToken ct)
        {
            var result = await mediator.Send(QueryCurrentExchangeRates.Request.Instance, ct);

            if (result.Unwrap(out var response, out var error))
            {
                await Send.OkAsync(CreateResponseBody(response), ct);
            }
            else
            {
                await Send.HandleHttpErrorAsync(error, HttpContext, ct);
            }
        }

        private static Response CreateResponseBody(QueryCurrentExchangeRates.Response response)
        {
            return new Response
            {
                EurExchangeRates = response.EurExchangeRates.Select(r => new EurRate
                {
                    Currency = r.Currency,
                    Rate = r.Rate,
                    LocalizedNames = r.LocalizedNames
                })
            };
        }
    }
}