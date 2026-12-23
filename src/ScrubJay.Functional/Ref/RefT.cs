using ScrubJay.Generics;

namespace ScrubJay.Functional;

[PublicAPI]
public ref struct Ref<T> :
    //IEqualityOperators<Ref<T>, Ref<T>, bool>,
    //IEqualityOperators<Ref<T>, T, bool>,
    IEquatable<Ref<T>>,
    IEquatable<T>
{
    public static bool operator ==(Ref<T> left, Ref<T> right) => left.Equals(right);
    public static bool operator !=(Ref<T> left, Ref<T> right) => !left.Equals(right);

    public static bool operator ==(Ref<T> left, T? right) => left.Equals(right);
    public static bool operator !=(Ref<T> left, T? right) => !left.Equals(right);

    public ref T Value;

    public bool IsNull => Unsafe.IsNullRef(in Value);

    public Ref(ref T value)
    {
        this.Value = ref value;
    }

    public readonly T Get()
    {
        return Value;
    }

    public void Set(T value)
    {
        Value = value;
    }

    public T Exchange(T value)
    {
        T old = Value;
        Value = value;
        return old;
    }

    public T CompareExchange(T value, T comparand)
    {
        T old = Value;
        if (EqualityComparer<T>.Default.Equals(Value, comparand))
        {
            Value = value;
        }
        return old;
    }

    public readonly bool Equals(Ref<T> other)
    {
        return Unsafe.AreSame<T>(ref Value, ref other.Value);
    }

    public readonly bool Equals(T? other)
    {
        return EqualityComparer<T>.Default.Equals(Value, other);
    }

    public override readonly bool Equals([NotNullWhen(true)] object? obj)
    {
        if (obj is T value)
            return Equals(value);
        return false;
    }

    public override readonly int GetHashCode() => HashCode.Combine(Value);

    public override readonly string ToString() => $"ref {TypeAlias.For(Value)} `{Anything.ToString(Value)}`";
}