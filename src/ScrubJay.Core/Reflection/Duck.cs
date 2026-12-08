using System.Linq.Expressions;
// ReSharper disable UnusedTypeParameter

namespace ScrubJay.Reflection;

public static class Scratch
{
    static Scratch()
    {
        dynamic duck = default!;
        text txt = "TRJ";
        
        

    }

    public static Ducker<T> Duck<T>(T value)
        where T : allows ref struct
    {
        return new(value);
    }
}

public readonly ref struct Reflection
{
    public readonly Type Type;
}

public readonly ref struct Ducker<T>
    where T : allows ref struct
{
    private readonly T _value;

    public Ducker(T value)
    {
        _value = value;
    }

    public bool Is<S>()
        where S : allows ref struct
    {
        throw Ex.NotImplemented();
    }
    
    public bool Is<S>([MaybeNullWhen(false)]out S sub)
        where S : allows ref struct
    {
        throw Ex.NotImplemented();
    }

    public bool Has<D>(D? del = default)
        where D : Delegate
    {
        throw Ex.NotImplemented();
    }

    public bool Has<I, M>(I? instance, Expression<Func<M>> expression)
    {
        throw Ex.NotImplemented();
    }
}