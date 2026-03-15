using System.Text.Json.Serialization;
using Api.Extensions;
using App.Queries;
using App.Types;
using FastEndpoints;
using FluentValidation;
using Mediator;

namespace Api.Endpoints;

public static class GetBankNoteCirculation
{
    public sealed record Query
    {
        [BindFrom("startDate")]
        public DateOnly? StartDate { get; init; }
        [BindFrom("endDate")]
        public DateOnly? EndDate { get; init; }
    }

    public sealed record Response
    {
        public IEnumerable<BankNoteInfo> Denominations { get; init; } = [];
    }

    public sealed record BankNoteInfo
    {
        [JsonPropertyName("denomination")]
        public required int Denomination { get; init; }

        [JsonPropertyName("observations")]
        public required Observations Observations { get; init; }
    }

    public sealed record Observations
    {
        [JsonPropertyName("values")]
        public IEnumerable<ValueObservation> Values { get; init; } = [];

        [JsonPropertyName("pieces")]
        public IEnumerable<PiecesObservation> Pieces { get; init; } = [];
    }

    public sealed record ValueObservation
    {
        [JsonPropertyName("date")]
        public DateOnly Date { get; init; }
        [JsonPropertyName("valueEur")]
        public decimal ValueEur { get; init; }
    }

    public sealed record PiecesObservation
    {
        [JsonPropertyName("date")]
        public DateOnly Date { get; init; }
        [JsonPropertyName("pieces")]
        public long Pieces { get; init; }
    }

    public sealed class Validator : Validator<Query>
    {
        public Validator()
        {
            RuleFor(r => r.StartDate)
                .LessThanOrEqualTo(r => r.EndDate)
                .When(r => r.StartDate.HasValue && r.EndDate.HasValue)
                .WithMessage("Start date must be less than or equal to end date.");

            RuleFor(r => r.StartDate)
                .NotEqual(default(DateOnly))
                .When(r => r.StartDate.HasValue)
                .WithMessage("Start date is invalid.");

            RuleFor(r => r.EndDate)
                .GreaterThanOrEqualTo(r => r.StartDate)
                .When(r => r.StartDate.HasValue && r.EndDate.HasValue)
                .WithMessage("End date must be greater than or equal to start date.");

            RuleFor(r => r.EndDate)
                .NotEqual(default(DateOnly))
                .When(r => r.EndDate.HasValue)
                .WithMessage("End date is invalid.");
        }
    }

    public sealed class Endpoint(IMediator mediator) : Endpoint<Query, Response>
    {
        public override void Configure()
        {
            Get("/circulation");
            AllowAnonymous();
            // Ideally, we'd like the response cache to be invalidated whenever new data is available.
            // We could achieve this by:
            //  1. using a cache key that includes the last updated date of the data,
            //  2. having a background service that periodically checks for updates and clears the cache when new data is available, or
            //  3. listening to events from the data source that indicate when new data is available and clearing the cache accordingly.
            // But, for simplicity, we'll just use a fixed duration of 1 hour, which should be sufficient to reduce calls without serving stale data.
            ResponseCache(
                durationSeconds: (int)TimeSpan.FromHours(1).TotalSeconds,
                varyByQueryKeys: ["startDate", "endDate"]
            );
        }

        public override async Task HandleAsync(Query req, CancellationToken ct)
        {
            var query = new QueryBankNoteCirculation.Query
            {
                StartDate = req.StartDate.HasValue
                    ? Option<DateOnly>.Some(req.StartDate.Value)
                    : Option<DateOnly>.None(),
                EndDate = req.EndDate.HasValue
                    ? Option<DateOnly>.Some(req.EndDate.Value)
                    : Option<DateOnly>.None(),
            };

            var result = await mediator.Send(query, ct);

            if (result.Unwrap(out var response, out var error))
            {
                var body = CreateResponseBody(response);

                await Send.OkAsync(body, ct);
            }
            else
            {
                await Send.AppErrorAsync(error, ct);
            }
        }

        private static Response CreateResponseBody(QueryBankNoteCirculation.Response r)
            => new()
            {
                Denominations = r.Denominations.Select(ConvertToBankNoteInfo)
            };

        private static BankNoteInfo ConvertToBankNoteInfo(QueryBankNoteCirculation.Denomination denomination)
        {
            return new BankNoteInfo
            {
                Denomination = denomination.Value,
                Observations = new Observations
                {
                    Values = denomination.Values.Select(v => new ValueObservation
                    {
                        Date = v.Period,
                        ValueEur = v.Value
                    }),
                    Pieces = denomination.Pieces.Select(p => new PiecesObservation
                    {
                        Date = p.Period,
                        Pieces = (long)p.Value
                    })
                }
            };
        }
    }
}