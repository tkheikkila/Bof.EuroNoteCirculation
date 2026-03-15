using System.Text.Json.Serialization;

namespace Api.DTOs;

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