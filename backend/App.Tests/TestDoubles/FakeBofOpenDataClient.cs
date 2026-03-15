using Bof.OpenData;
using Results;

namespace App.Tests.TestDoubles;

internal sealed class FakeBofOpenDataClient : IBofOpenDataClient
{
    private readonly Dictionary<(Type responseType, string pathAndQuery), object> _responses = [];

    public List<string> RequestedPaths { get; } = [];

    public int RequestCount => RequestedPaths.Count;

    public void Setup<T>(string pathAndQuery, Result<T, HttpError> result)
        where T : class
    {
        _responses[(typeof(T), pathAndQuery)] = result;
    }

    public ValueTask<Result<T, HttpError>> GetAsync<T>(string pathAndQuery, CancellationToken cancellationToken = default)
        where T : class
    {
        RequestedPaths.Add(pathAndQuery);

        if (_responses.TryGetValue((typeof(T), pathAndQuery), out var response))
        {
            return ValueTask.FromResult((Result<T, HttpError>)response);
        }

        throw new InvalidOperationException($"No fake response configured for {typeof(T).Name} at path '{pathAndQuery}'.");
    }
}
