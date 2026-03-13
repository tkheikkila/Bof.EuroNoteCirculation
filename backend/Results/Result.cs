namespace Results;

public class Result<T, TError>
{
    private readonly T _value;
    private readonly TError _error;
    private readonly bool _ok;

    private Result(bool ok, T value, TError error)
        => (_ok, _value, _error) = (ok,  value, error);

    public static Result<T, TError> Ok(T value) => new(true, value, default!);
    public static Result<T, TError> Error(TError error) => new(false, default!, error);
}