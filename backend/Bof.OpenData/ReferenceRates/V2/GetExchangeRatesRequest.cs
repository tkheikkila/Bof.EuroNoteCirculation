using System.Text;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Mediator;
using Results;

namespace Bof.OpenData.ReferenceRates.V2;

public static class GetExchangeRates
{
    public sealed record Request : IRequest<Result<ExchangeRate[], HttpError>>
    {
        public string? Type { get; init; }
        public DateOnly? StartDate { get; init; }
        public DateOnly? EndDate { get; init; }
        public string[] Currencies { get; init; } = [];
        public bool IncludeCurrenciesNotPublishedByEcb { get; init; } = false;
    }

    public sealed record ExchangeRate
    {
        public ObservationRate[] ExchangeRates { get; init; } = [];
        public required string Currency { get; init; }
        public required string CurrencyDenom { get; init; }
        public required string CurrencyNameFi { get; init; }

        public required string CurrencyNameSe { get; init; }

        public required string CurrencyNameEn { get; init; }

        public required string ECBPublished { get; init; }

    }

    public sealed record ObservationRate
    {
        /// <summary>
        /// Date when the exchange rate was observed.
        /// </summary>
        /// <value>
        /// Observed in Finnish date format of dd.MM.yyyy, e.g. 31.12.2023
        /// </value>
        [JsonPropertyName("ObservationDate")]
        [JsonConverter(typeof(BofDateOnlyJsonConverter))]
        public DateOnly Date { get; init; }

        /// <summary>
        /// Rate from currency to EUR.
        /// </summary>
        /// <remarks>
        /// The API returns this as a string using decimal comma and may omit the leading zero (e.g. ",9034000000").
        /// </remarks>
        [JsonPropertyName("Value")]
        [JsonConverter(typeof(BofDecimalJsonConverter))]
        public decimal Value { get; init; }
    }

    internal sealed class Handler (IBofOpenDataClient client) : IRequestHandler<Request, Result<ExchangeRate[], HttpError>>
    {
        public async ValueTask<Result<ExchangeRate[], HttpError>> Handle(Request request, CancellationToken cancellationToken)
        {
            var pathAndQuery = $"/referencerates/v2/api/V2{BuildQuery(request)}";

            // NOTE: The caching for the result occurs on the API side of things.
            //       If this was used in more places, we might want to add caching on the client side as well, but for now this is sufficient.

            return await client.GetAsync<ExchangeRate[]>(pathAndQuery, cancellationToken);
        }

        private static string BuildQuery(Request request)
        {
            var uri = new StringBuilder("?");
            if (!string.IsNullOrEmpty(request.Type))
            {
                uri.Append("type=").Append(request.Type).Append('&');
            }
            if (request.StartDate.HasValue)
            {
                uri.Append("startDate=").Append(request.StartDate.Value.ToString("yyyy-MM-dd")).Append('&');
            }
            if (request.EndDate.HasValue)
            {
                uri.Append("endDate=").Append(request.EndDate.Value.ToString("yyyy-MM-dd")).Append('&');
            }
            if (request.Currencies.Length > 0)
            {
                uri.Append("currencies=").Append(string.Join(",", request.Currencies)).Append('&');
            }
            if (request.IncludeCurrenciesNotPublishedByEcb)
            {
                uri.Append("includeNonECBPublCur=true&");
            }
            // Remove the trailing '&' or '?' (guaranteed to exist)
            uri.Length--;
            return uri.ToString();
        }
    }
}

internal sealed class BofDateOnlyJsonConverter : JsonConverter<DateOnly>
{
    private const string DateFormat = "dd.MM.yyyy";

    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException("ObservationDate must be a string.");
        }

        var value = reader.GetString();
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new JsonException("ObservationDate cannot be empty.");
        }

        if (DateOnly.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
        {
            return result;
        }

        throw new JsonException($"Invalid ObservationDate '{value}'. Expected format {DateFormat}.");
    }

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString(DateFormat, CultureInfo.InvariantCulture));
}

internal sealed class BofDecimalJsonConverter : JsonConverter<decimal>
{
    public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number && reader.TryGetDecimal(out var number))
        {
            return number;
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            var value = reader.GetString();
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new JsonException("Value cannot be empty.");
            }

            var normalized = value.Trim().Replace(',', '.');

            if (normalized.StartsWith(".", StringComparison.Ordinal))
            {
                normalized = $"0{normalized}";
            }

            if (decimal.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
            {
                return result;
            }

            throw new JsonException($"Invalid decimal value '{value}'.");
        }

        throw new JsonException("Value must be a number or string.");
    }

    public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString(CultureInfo.InvariantCulture));
}
