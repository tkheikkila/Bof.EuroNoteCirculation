using System.Text;
using System.Text.Json.Serialization;
using Mediator;
using Results;

namespace Bof.OpenData.TimeSeries.V4;


public static class GetObservations
{
    public sealed record Request(
        string DataSet,
        DateOnly FromDate,
        DateOnly ToDate
    ) : IRequest<Result<Response, HttpError>>;

    public sealed record Response
    {
        // There's paging data returned in the response, but since we're only requesting a single page of data, we can ignore it for now.
        // If we need to support paging in the future, we can always add it to the response.
        [JsonPropertyName("items")]
        public Series[] Items { get; init; } = [];
    }

    public sealed record Series
    {
        [JsonPropertyName("dataset")]
        public string DataSet { get; init; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; init; } = string.Empty;

        [JsonPropertyName("observations")]
        public Observation[] Observations { get; init; } = [];
    }

    public sealed record Observation
    {
        [JsonPropertyName("period")]
        public DateOnly Period { get; init; }

        [JsonPropertyName("periodCode")]
        public string PeriodCode { get; init; } = "";

        [JsonPropertyName("value")]
        public decimal Value { get; init; }
    }

    internal sealed class Handler(IBofOpenDataClient client) : IRequestHandler<Request, Result<Response, HttpError>>
    {
        public async ValueTask<Result<Response, HttpError>> Handle(Request request, CancellationToken cancellationToken)
        {
            const int expectedItems = 14; // 7 denominations * 2 units (value, count)

            var pathAndQuery = new StringBuilder("/v4/observations/").Append(request.DataSet)
                // HACK: The API is known to produce 2 units (value, count) of 7 different banknotes (5, 10, 20, 50, 100, 200, 500) meaning 14 items.
                //       Therefore, we can just get a single page of size 15 containing all the data + 1 for unexpected future changes.
                .Append("?page=1&pageSize=").Append(expectedItems + 1)
                // API expects RFC3339 dates.
                // We could use "O" format as RFC3339 is a subset of ISO 8601, but let's be explicit and use "yyyy-MM-dd" format to avoid any confusion.
                .Append("&startPeriod=").Append($"{request.FromDate:yyyy-MM-dd}")
                .Append("&endPeriod=").Append($"{request.ToDate:yyyy-MM-dd}")
                .ToString();

            // NOTE: The caching for the result occurs on the API side of things.
            //       If this was used in more places, we might want to add caching on the client side as well, but for now this is sufficient.
            var result = await client.GetAsync<Response>(pathAndQuery, cancellationToken);

            return result.Then<Response>(response =>
                {
                    if (response.Items.Length != expectedItems)
                    {
                        return new HttpError.UnexpectedResponse(
                            $"Received maximum number of items ({response.Items.Length}) in response, which may indicate that there are more items available that weren't accounted for. " +
                            "Consider implementing paging to retrieve all data."
                        );
                    }

                    return response;
                }
            );
        }
    }
}