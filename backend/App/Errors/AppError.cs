namespace App.Errors;

public abstract record AppError
{
    /// <summary>The request contained invalid data.</summary>
    public sealed record ValidationFailure(IReadOnlyDictionary<string, string[]> Errors) : AppError;

    /// <summary>A downstream dependency failed or returned an unexpected response.</summary>
    public sealed record DependencyError : AppError;

    /// <summary>A downstream dependency did not respond in time.</summary>
    public sealed record DependencyTimeout : AppError;
    /// <summary>A downstream dependency was unavailable, e.g. due to maintenance or an outage.</summary>
    public sealed record DependencyUnavailable : AppError;

    /// <summary>The request was cancelled by the caller.</summary>
    public sealed record RequestCancelled : AppError;
}
