using System.Diagnostics.CodeAnalysis;

namespace Results;

public class Result<T, TError>
{
    private readonly T _value;
    private readonly TError _error;
    private readonly bool _ok;

    private Result(bool ok, T value, TError error)
        => (_ok, _value, _error) = (ok,  value, error);

    public TResult Match<TResult>(Func<T, TResult> onOk, Func<TError, TResult> onError)
        => _ok ? onOk(_value) : onError(_error);

    public Result<TResult, TError> Then<TResult>(Func<T, Result<TResult, TError>> next)
        => _ok ? next(_value) : Result<TResult, TError>.Error(_error);

    public Result<TResult, TError> Map<TResult>(Func<T, TResult> map)
        => Then<TResult>(x => map(x));

    public Result<(T left, TOther right), (TError? left, TOtherError? right)> And<TOther, TOtherError>(Result<TOther, TOtherError> other)
    {
        return _ok && other._ok
            ? Result<(T, TOther), (TError?, TOtherError?)>.Ok((_value, other._value))
            : Result<(T, TOther), (TError?, TOtherError?)>.Error((_error, other._error));
    }
    
    public bool Unwrap([MaybeNullWhen(false)] out T value, [MaybeNullWhen(true)] out TError error)
    {
        value = _value;
        error = _error;
        return _ok;
    }

    public static Result<T, TError> Ok(T value) => new(true, value, default!);
    public static Result<T, TError> Error(TError error) => new(false, default!, error);

    public static implicit operator Result<T, TError>(T value) => Ok(value);
    public static implicit operator Result<T, TError>(TError error) => Error(error);
}