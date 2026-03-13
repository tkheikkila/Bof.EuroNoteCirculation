using MediatR;
using Results;

namespace Bof.OpenData.ReferenceRates.V2;

public static class GetExchangeRates
{
    public const string Endpoint = "/referencerates/v2/api/V2";

    public sealed record Request : IRequest<Result<ExchangeRateInfo[], Error>>
    {
        public string? Type { get; init; }
        public DateOnly? StartDate { get; init; }
        public DateOnly? EndDate { get; init; }
        public string[] Currencies { get; init; } = [];
        public bool IncludeCurrenciesNotPublishedByEcb { get; init; } = false;
    }

    public abstract record Error
    {
        private Error() { }

        public sealed record NotFound(string Message) : Error;
        public sealed record NetworkFailure : Error;
    }

    public sealed record ExchangeRateInfo
    {
        public ObservationRate[]? ExchangeRates { get; init; } = [];
        public string? Currency { get; init; }
        public string? CurrencyDenom { get; init; }
        public string? CurrencyNameFi { get; init; }

        public string? CurrencyNameSe { get; init; }

        public string? CurrencyNameEn { get; init; }

        public string? ECBPublished { get; init; }

    }

    public sealed record ObservationRate
    {
        /// <summary>
        /// Date when the exchange rate was observed.
        /// </summary>
        /// <value>
        /// Observed in Finnish date format of dd.MM.yyyy, e.g. 31.12.2023
        /// </value>
        /// <remarks>
        /// Spec says "not required", therefore nullable
        /// </remarks>
        public DateOnly? Date { get; init; }

        /// <summary>
        /// Rate from currency to EUR.
        /// </summary>
        /// <remarks>
        /// Spec says this is a <see cref="double"/>, but the API can return a string with 10 decimal places, so we use <see cref="decimal"/> to accommodate both cases without losing precision.
        /// </remarks>
        /// Spec says "not required", therefore nullable
        public decimal? Value { get; init; }
    }
}
