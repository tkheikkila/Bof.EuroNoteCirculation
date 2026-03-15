using System.Diagnostics;
using Results;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Bof.OpenData;

public abstract record HttpError
{
    public sealed record NetworkError : HttpError;

    public sealed record CancelledByCaller : HttpError;

    public sealed record CancelledByTimeout : HttpError;

    public sealed record UnexpectedStatusCode(int StatusCode, string? Content) : HttpError;

    public sealed record UnexpectedResponse(string? Content) : HttpError;

    public sealed record DeserializationFailure(string? Content) : HttpError;
}

public interface IBofOpenDataClient
{
    ValueTask<Result<T, HttpError>> GetAsync<T>(string pathAndQuery, CancellationToken cancellationToken = default) where T : class;
}

internal sealed class BofOpenDataClient : IBofOpenDataClient
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonSerializerOptions;

    public BofOpenDataClient(HttpClient client, IOptions<JsonSerializerOptions> options)
    {
        _client = client;
        // Hardcoded is good enough for this demo, but should be coming from configuration in a real application.
        _client.BaseAddress = new Uri("https://api.boffsaopendata.fi");
        _client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        _client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("text/json"));
        _jsonSerializerOptions = options.Value;
    }

    public async ValueTask<Result<T, HttpError>> GetAsync<T>(string pathAndQuery, CancellationToken cancellationToken = default)
        where T : class
    {
        using var activity = Activity.Current?.Source.StartActivity(ActivityKind.Client);
        activity?.SetTag("response.type.full_name", typeof(T).FullName);
        activity?.SetTag("request.path_and_query", pathAndQuery);

        try
        {
            var response = await _client.GetAsync(pathAndQuery, cancellationToken);

            activity?.SetTag("response.http_status_code", response.StatusCode);

            var textContent = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                activity?.SetStatus(ActivityStatusCode.Error, nameof(HttpError.UnexpectedStatusCode));
                return new HttpError.UnexpectedStatusCode((int)response.StatusCode, textContent);
            }

            if (string.IsNullOrWhiteSpace(textContent))
            {
                activity?.SetStatus(ActivityStatusCode.Error, nameof(HttpError.UnexpectedResponse));
                return new HttpError.UnexpectedResponse(textContent);
            }

            T? content = null;

            try
            {
                content = JsonSerializer.Deserialize<T>(textContent, _jsonSerializerOptions);
            }
            catch (Exception ex)
            {
                activity?.AddException(ex);
                activity?.SetStatus(ActivityStatusCode.Error, nameof(HttpError.DeserializationFailure));
                return new HttpError.DeserializationFailure(textContent);
            }

            if (content is null)
            {
                activity?.SetStatus(ActivityStatusCode.Error, nameof(HttpError.UnexpectedResponse));
                return new HttpError.UnexpectedResponse(textContent);
            }

            activity?.SetStatus(ActivityStatusCode.Ok);
            // Valid response
            return content;

        }
        catch (OperationCanceledException ex) when (ex.CancellationToken == cancellationToken)
        {
            // The operation was cancelled by the caller.
            activity?.AddException(ex);
            activity?.SetStatus(ActivityStatusCode.Error, nameof(HttpError.CancelledByCaller));
            return new HttpError.CancelledByCaller();
        }
        catch (OperationCanceledException ex)
        {
            // The operation was cancelled by a timeout or some other reason.
            activity?.AddException(ex);
            activity?.SetStatus(ActivityStatusCode.Error, nameof(HttpError.CancelledByTimeout));
            return new HttpError.CancelledByTimeout();
        }
        catch (HttpRequestException ex)
        {
            // Assume that any HttpRequestException is a network error for now.
            // It may not be true, but digging into the exception to determine the exact cause is likely not worth the effort at this time.
            activity?.AddException(ex);
            activity?.SetStatus(ActivityStatusCode.Error, nameof(HttpError.NetworkError));
            return new HttpError.NetworkError();
        }
    }
}