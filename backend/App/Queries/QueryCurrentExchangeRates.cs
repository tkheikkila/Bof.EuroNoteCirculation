using App.Errors;
using Bof.OpenData;
using Bof.OpenData.ReferenceRates.V2;
using Mediator;
using Results;

namespace App.Queries;

public static class QueryCurrentExchangeRates
{
    public sealed record Request : IRequest<Result<Response, AppError>>
    {
        public static readonly Request Instance = new();

        private Request(){}
    }


    public sealed record Response
    {
        public required IEnumerable<EurExchangeRate> EurExchangeRates { get; init; }
    }

    public sealed record EurExchangeRate
    {
        public required string Currency { get; init; }
        public required decimal Rate { get; init; }
        public required Dictionary<string, string> LocalizedNames { get; init; }
    }


    internal sealed class Handler(IMediator mediator) : IRequestHandler<Request, Result<Response, AppError>>
    {
        public async ValueTask<Result<Response, AppError>> Handle(Request request, CancellationToken cancellationToken)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var exchangeRateRequest = new GetExchangeRates.Request
            {
                StartDate = today,
                EndDate = today
            };

            var rates = await mediator.Send(exchangeRateRequest, cancellationToken);

            return rates.Match<Result<Response, AppError>>(
                onOk: values => new Response
                {
                    EurExchangeRates = values
                        .Where(r => string.Equals(r.CurrencyDenom, "EUR", StringComparison.InvariantCultureIgnoreCase))
                        .Select(ToEurExchangeRate)
                },
                onError: error => MapToAppError(error)
            );
        }

        private static AppError MapToAppError(HttpError error) => error switch
        {
            HttpError.CancelledByCaller => new AppError.RequestCancelled(),
            HttpError.CancelledByTimeout => new AppError.DependencyTimeout(),
            HttpError.NetworkError => new AppError.DependencyUnavailable(),
            _ => new AppError.DependencyError()
        };

        private static EurExchangeRate ToEurExchangeRate(GetExchangeRates.ExchangeRate rate)
        {
            return new EurExchangeRate
            {
                Currency = rate.Currency,
                // The API always returns the effective exchange rate for the start date of the query,
                // so we can safely take the first item in the list of exchange rates.
                Rate = rate.ExchangeRates[0].Value,
                LocalizedNames = new Dictionary<string, string>
                {
                    { "fi", rate.CurrencyNameFi },
                    { "se", rate.CurrencyNameSe },
                    { "en", rate.CurrencyNameEn }
                }
            };
        }
    }
}