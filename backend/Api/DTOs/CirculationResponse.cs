using System.Text.Json.Serialization;

namespace Api.DTOs;

public sealed record CirculationResponse
{
    [JsonPropertyName("startDate")]
    public DateOnly StartDate { get; init; }

    [JsonPropertyName("endDate")]
    public DateOnly EndDate { get; init; }

    [JsonPropertyName("denominations")]
    public BankNoteDenomination[] Denominations { get; init; } = [];
}