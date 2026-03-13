using System.Text.Json.Serialization;

namespace Api.DTOs;

public sealed record BankNoteDenomination
{
    [JsonPropertyName("denomination")]
    public int Denomination { get; init; }

    [JsonPropertyName("totalCount")]
    public int TotalCount { get; init; }

    [JsonPropertyName("totalValueEur")]
    public decimal TotalValueEur { get; init; }

    [JsonPropertyName("otherCurrencies")]
    public CurrencyValue[] OtherCurrencies { get; init; } = [];
}