#pragma warning disable CA1716 // Identifiers should not match keywords

using System.ComponentModel;
using ScrubJay.Generics;

namespace ScrubJay.Functional;

[PublicAPI]
[DebuggerDisplay("{Display,nq}")]
[Union]
[StructLayout(LayoutKind.Auto)]
public readonly ref struct ArsOption<T> :
    // IEqualityOperators<RefOption<T>, RefOption<T>, bool>,
    IEquatable<ArsOption<T>>
// IEnumerable<T>
    where T : allows ref struct
{
    public static implicit operator bool(in ArsOption<T> option) => option._isSome;

    public static implicit operator ArsOption<T>(Option.None _) => default;
    public static implicit operator ArsOption<T>(T value) => new(value);

    public static bool operator true(in ArsOption<T> option) => option._isSome;
    public static bool operator false(in ArsOption<T> option) => !option._isSome;

    public static bool operator ==(ArsOption<T> left, ArsOption<T> right) => left.Equals(right);
    public static bool operator !=(ArsOption<T> left, ArsOption<T> right) => !left.Equals(right);


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ArsOption<T> Some(T value) => new(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ArsOption<T> None() => default;


    internal readonly bool _isSome;
    internal readonly T? _value;

    public ArsOption(Option.None _)
    {
        this = default;
    }

    public ArsOption(T some)
    {
        _isSome = true;
        _value = some;
    }


#region union

    [DebuggerHidden, EditorBrowsable(EditorBrowsableState.Never)]
    public bool HasValue => _isSome && _value is not null && Anything.CanBox(_value);

    [DebuggerHidden, EditorBrowsable(EditorBrowsableState.Never)]
    public object? Value
    {
        get
        {
            if (_isSome)
            {
                return Anything.BoxedOrDefault(_value);
            }

            return default(Option.None);
        }
    }

    [DebuggerHidden, EditorBrowsable(EditorBrowsableState.Never)]
    public bool TryGetValue([NotNullWhen(true)] out T? value)
    {
        if (_isSome && _value is not null)
        {
            value = _value;
            return true;
        }

        value = default;
        return false;
    }

    [DebuggerHidden, EditorBrowsable(EditorBrowsableState.Never)]
    public bool TryGetValue(out Option.None none)
    {
        none = default;
        return !_isSome;
    }

#endregion

#region Some

    public bool IsSome() => _isSome;

    public bool IsSome([MaybeNullWhen(false)] out T value)
    {
        value = _value;
        return _isSome;
    }

    public T SomeOr(T fallback)
    {
        if (_isSome)
            return _value!;
        return fallback!;
    }

    public T SomeOr(Func<T> getFallback)
    {
        if (_isSome)
            return _value!;
        ArgumentNullException.ThrowIfNull(getFallback);
        return getFallback();
    }

    public T SomeOrThrow()
    {
        if (_isSome)
            return _value!;
        throw new InvalidOperationException($"{Display()} is not Some");
    }

#endregion

#region None

    public bool IsNone() => !_isSome;

#endregion

#region Match

    public void Match(Action<T>? onSome)
    {
        if (_isSome)
        {
            onSome?.Invoke(_value!);
        }
    }

    public void Match(Action<T>? onSome, Action? onNone)
    {
        if (_isSome)
        {
            onSome?.Invoke(_value!);
        }
        else
        {
            onNone?.Invoke();
        }
    }

    public void Match(Action<T>? onSome, Action<Option.None>? onNone)
    {
        if (_isSome)
        {
            onSome?.Invoke(_value!);
        }
        else
        {
            onNone?.Invoke(default);
        }
    }

    public R Match<R>(Func<T, R> onSome, Func<R> onNone)
#if NET9_0_OR_GREATER
        where R : allows ref struct
#endif
    {
        if (_isSome)
        {
            ArgumentNullException.ThrowIfNull(onSome);
            return onSome.Invoke(_value!);
        }
        else
        {
            ArgumentNullException.ThrowIfNull(onNone);
            return onNone.Invoke();
        }
    }

    public R Match<R>(Func<T, R> onSome, Func<Option.None, R> onNone)
#if NET9_0_OR_GREATER
        where R : allows ref struct
#endif
    {
        if (_isSome)
        {
            ArgumentNullException.ThrowIfNull(onSome);
            return onSome.Invoke(_value!);
        }
        else
        {
            ArgumentNullException.ThrowIfNull(onNone);
            return onNone.Invoke(default);
        }
    }

    public ArsOption<R> Match<R>(Func<T, ArsOption<R>>? onSome, Func<ArsOption<R>>? onNone)
#if NET9_0_OR_GREATER
        where R : allows ref struct
#endif
    {
        if (_isSome)
        {
            if (onSome is not null)
                return onSome(_value!);
        }
        else
        {
            if (onNone is not null)
                return onNone();
        }

        return default;
    }

    public ArsOption<R> Match<R>(Func<T, ArsOption<R>>? onSome, Func<Option.None, ArsOption<R>>? onNone)
#if NET9_0_OR_GREATER
        where R : allows ref struct
#endif
    {
        if (_isSome)
        {
            if (onSome is not null)
                return onSome(_value!);
        }
        else
        {
            if (onNone is not null)
                return onNone(default);
        }

        return default;
    }

#endregion

#region Logic

    public ArsOption<T> Or(ArsOption<T> other)
    {
        if (_isSome)
        {
            return this;
        }
        else
        {
            return other;
        }
    }

    public ArsOption<T> Xor(ArsOption<T> other)
    {
        if (_isSome && !other._isSome)
        {
            return this;
        }

        return other;
    }

#endregion

#region Linq

    // https://learn.microsoft.com/en-us/dotnet/csharp/linq/standard-query-operators/

    public ArsOption<N> OfType<N>()
        where N : allows ref struct
    {
        if (_isSome && Anything.Is<T, N>(_value!, out var converted))
            return converted;

        return default;
    }

    public ArsOption<T> Where(Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        if (_isSome && predicate(_value!))
        {
            return this;
        }
        return default;
    }

    public ArsOption<N> Select<N>(Func<T, N> selector)
        where N : allows ref struct
    {
        ArgumentNullException.ThrowIfNull(selector);
        if (_isSome)
        {
            return selector(_value!);
        }
        return default;
    }

    public ArsOption<N> SelectMany<N>(Func<T, ArsOption<N>> selector)
        where N : allows ref struct
    {
        ArgumentNullException.ThrowIfNull(selector);
        if (_isSome)
        {
            return selector(_value!);
        }
        return default;
    }

    public ArsOption<R> SelectMany<K, R>(
        Func<T, ArsOption<K>> selector,
        Func<T, K, R> projector)
        where K : allows ref struct
        where R : allows ref struct
    {
        if (_isSome)
        {
            ArgumentNullException.ThrowIfNull(selector);
            if (selector(_value!).IsSome(out var selection))
            {
                ArgumentNullException.ThrowIfNull(projector);
                return projector(_value!, selection);
            }
        }
        return default;
    }

    public bool All(Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return _isSome && predicate(_value!);
    }

    public bool Any(Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return _isSome && predicate(_value!);
    }

    public bool Contains(T? value)
    {
        return _isSome && Anything.Equals(_value, value);
    }

    public bool Contains(T? value, IEqualityComparer<T>? comparer)
    {
        if (_isSome)
        {
            if (comparer is not null)
            {
                return comparer.Equals(_value, value);
            }
            return Anything.Equals(_value, value);
        }

        return false;
    }

    public ArsOptionEnumerator<T> GetEnumerator() => _isSome ? new ArsOptionEnumerator<T>(_value!) : default;

#endregion


#region Relation

    public bool Equals(ArsOption<T> other)
    {
        if (_isSome)
        {
            return other._isSome && Anything.Equals<T>(_value, other._value);
        }
        else
        {
            return !other._isSome;
        }
    }

    public override bool Equals([NotNullWhen(true)] object? obj) => false;

    public override int GetHashCode()
    {
        if (_isSome)
        {
            return Anything.GetHashCode(_value);
        }
        else
        {
            return 0; // Option.None's Hash Code
        }
    }

#endregion

#region Display

    public string Display()
    {
        if (_isSome)
        {
            return $"{typeof(ArsOption<T>).Alias}.Some({Anything.ToString(_value)})";
        }
        else
        {
            return $"{typeof(ArsOption<T>).Alias}.Some";
        }
    }

    public override string ToString()
    {
        if (_isSome)
        {
            return $"Some({Anything.ToString(_value)})";
        }
        else
        {
            return nameof(Option.None);
        }
    }

#endregion
}