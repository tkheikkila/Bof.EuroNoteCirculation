using System.Text.Json.Serialization;

namespace Api.DTOs;

public sealed record CurrencyValue
{
    [JsonPropertyName("currencyCode")]
    public required string CurrencyCode { get; init; }

    [JsonPropertyName("value")]
    public decimal Value { get; init; }
}