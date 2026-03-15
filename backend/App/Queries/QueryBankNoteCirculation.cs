using System.Diagnostics;
using App.Errors;
using App.Helpers;
using Bof.OpenData;
using Bof.OpenData.Constants;
using Bof.OpenData.TimeSeries.V4;
using App.Types;
using Mediator;
using Results;

namespace App.Queries;

public static class QueryBankNoteCirculation
{
    public sealed record Query : IRequest<Result<Response, AppError>>
    {
        public Option<DateOnly> StartDate { get; init; } = Option<DateOnly>.None();
        public Option<DateOnly> EndDate { get; init; } = Option<DateOnly>.None();
    }

    public sealed record Response
    {
        public required IEnumerable<Denomination> Denominations { get; init; }
    }

    public sealed record Denomination
    {
        public required int Value { get; init; }
        public required List<Observation> Values { get; init; }
        public required List<Observation> Pieces { get; init; }
    }

    public sealed record Observation
    {
        public required DateOnly Period { get; init; }
        public required string PeriodCode { get; init; }
        public required decimal Value { get; init; }
    }

    internal sealed class Handler(IMediator mediator) : IRequestHandler<Query, Result<Response, AppError>>
    {
        public async ValueTask<Result<Response, AppError>> Handle(Query request, CancellationToken cancellationToken)
        {
            using var activity = Activity.Current?.Source.StartActivity(ActivityKind.Internal);

            if (!DateRangeDefaults.TryResolve(
                request.StartDate,
                request.EndDate,
                DateOnly.FromDateTime(DateTime.Today),
                out var startDate,
                out var endDate,
                out var validationErrors))
            {
                activity?.SetStatus(ActivityStatusCode.Error);
                return new AppError.ValidationFailure(validationErrors);
            }

            activity?.SetTag("query.start_date", startDate);
            activity?.SetTag("query.end_date", endDate);

            var dataSetRequest = new GetObservations.Request(DataSets.BankNoteCirculation, startDate, endDate);

            var result = await mediator.Send(dataSetRequest, cancellationToken);

            return result.Match<Result<Response, AppError>>(
                onOk: response =>
                {
                    activity?.SetStatus(ActivityStatusCode.Ok);
                    return new Response
                    {
                        Denominations = ConvertToSeriesByDenomination(response)
                    };

                },
                onError: error =>
                {
                    activity?.SetStatus(ActivityStatusCode.Error, error.GetType().Name);
                    return MapToAppError(error);
                }
            );
        }

        private static AppError MapToAppError(HttpError error) => error switch
        {
            HttpError.CancelledByCaller => new AppError.RequestCancelled(),
            HttpError.CancelledByTimeout => new AppError.DependencyTimeout(),
            _ => new AppError.DependencyError()
        };

        private static IEnumerable<Denomination> ConvertToSeriesByDenomination(GetObservations.Response response)
        {
            Dictionary<int, Denomination> denominations = new();

            foreach (var item in response.Items)
            {
                var (noteEur, unit) = ParseName(item.Name);

                if (!denominations.TryGetValue(noteEur, out var denomination))
                {
                    denomination = new Denomination
                    {
                        Value = noteEur,
                        Values = [],
                        Pieces = []
                    };
                    denominations.Add(noteEur, denomination);
                }

                switch (unit)
                {
                    case Units.ValueInBasicUnits:
                        denomination.Values.AddRange(item.Observations.Select(ToObservation));
                        break;

                    case Units.Pieces:
                        denomination.Pieces.AddRange(item.Observations.Select(ToObservation));
                        break;

                    default:
                        // We don't recognize this unit, so we'll just ignore it for now. We can always add support for it later if needed.
                        continue;
                }
            }

            // Order the denominations by their value, just in case they're not returned in order from the API. This will make it easier to work with the data later on.
            return denominations.OrderBy(d => d.Key)
                .Select(d => d.Value)
                .Select(d =>
                {
                    d.Values.Sort((a, b) => a.Period.CompareTo(b.Period));
                    d.Pieces.Sort((a, b) => a.Period.CompareTo(b.Period));
                    return d;
                }
                );
        }

        private static Observation ToObservation(GetObservations.Observation observation)
            => new()
            {
                Period = observation.Period,
                PeriodCode = observation.PeriodCode,
                Value = observation.Value
            };

        private static (int denomination, string unit) ParseName(string name)
        {
            // M.FI.NC.BN.EUR.<BKN_DENOM>.ALL.<UNIT>.ST.F.XX
            // Let's just get it working first, and then we can consider getting the actual structure of the name properly defined in the API client if needed.
            // For now, we'll just hard code the indices for the parts we need.
            const int BKN_DENOM = 5;
            const int UNIT = 7;
            ArgumentException.ThrowIfNullOrEmpty(name);
            var parts = name.Split('.');
            var denominationStr = parts[BKN_DENOM];
            var unit = parts[UNIT];

            // BNK_DENOM is in the format of "B<denomination>", e.g. "B5", "B10", etc. Let's just parse the number part of it.
            var denomination = int.Parse(denominationStr[1..]);

            return (denomination, unit);
        }
    }
}
