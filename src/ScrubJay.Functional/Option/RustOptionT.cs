// ReSharper disable once CheckNamespace

namespace ScrubJay.Functional.Rust;

// https://doc.rust-lang.org/std/option/index.html
// https://doc.rust-lang.org/std/option/enum.Option.html
/* Todo:
 * [ ] - ? operator 'support' via GetAwaiter  -- https://doc.rust-lang.org/std/option/index.html#the-question-mark-operator-
 *
 */
public delegate R InFunc<T, out R>(ref readonly T value);

public static class RustOption
{
    public static RustOption<T> Some<T>(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new RustOption<T>(value);
    }

    public static RustOption<T> None<T>() => default;
}

public readonly struct RustOption<T>
{
    /// <summary>
    /// No value.
    /// </summary>
    /// <returns></returns>
    /// <seealso href="https://doc.rust-lang.org/std/option/enum.Option.html#variant.None"/>
    public static RustOption<T> None() => default;

    /// <summary>
    /// Some value of <see cref="Type"/> <typeparamref name="T"/>.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static RustOption<T> Some(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new RustOption<T>(value);
    }


    private readonly T? _value;
    private readonly bool _isSome;

    internal RustOption(T value)
    {
        Debug.Assert(value is not null);
        _isSome = true;
        _value = value;
    }

    #region Querying the variant

    /// <summary>
    /// Returns <c>true</c> if the <see cref="Option{T}"/> is a <see cref="Some"/> value.
    /// </summary>
    /// <returns></returns>
    /// <seealso href="https://doc.rust-lang.org/std/option/enum.Option.html#method.is_some"/>
    public bool IsSome()
    {
        return _isSome;
    }

    /// <summary>
    /// Returns <c>true</c> if the <see cref="Option{T}"/> is a <see cref="Some"/> and the value inside of it matches a predicate.
    /// </summary>
    /// <param name="f"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    /// <seealso href="https://doc.rust-lang.org/std/option/enum.Option.html#method.is_some_and"/>
    public bool IsSomeAnd(InFunc<T, bool> f)
    {
        ArgumentNullException.ThrowIfNull(f);
        return _isSome && f(in _value!);
    }

    /// <summary>
    /// Returns <c>true</c> if the <see cref="Option{T}"/> is a <see cref="None"/> value.
    /// </summary>
    /// <returns></returns>
    /// <seealso href="https://doc.rust-lang.org/std/option/enum.Option.html#method.is_none"/>
    public bool IsNone()
    {
        return !_isSome;
    }

    /// <summary>
    /// Returns <c>true</c> if the <see cref="Option{T}"/> is a <see cref="None"/> or the value inside of it matches a predicate.
    /// </summary>
    /// <param name="f"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    /// <seealso href="https://doc.rust-lang.org/std/option/enum.Option.html#method.is_none_or"/>
    public bool IsNoneOr(InFunc<T, bool> f)
    {
        ArgumentNullException.ThrowIfNull(f);
        return !_isSome || f(in _value!);
    }
    
    #endregion
    
    #region Adapters for working with references
    
    
    
    #endregion
}