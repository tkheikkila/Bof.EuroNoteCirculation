using System.Diagnostics.CodeAnalysis;

namespace App.Types;

public readonly struct Option<T>
{
    private readonly bool _some;
    private readonly T _value;

    private Option(T value, bool hasValue)
        => (_value, _some) = (value, hasValue);

    public bool Unwrap([MaybeNullWhen(false)] out T value)
    {
        value = _value;
        return _some;
    }

    public T GetValueOrDefault(T defaultValue) => _some ? _value : defaultValue;

    public static Option<T> Some(T value) => new(value, true);
    public static Option<T> None() => new(default!, false);

    public static implicit operator Option<T>(T value) => Some(value);
}