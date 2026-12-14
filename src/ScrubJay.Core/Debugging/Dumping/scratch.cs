using ScrubJay.Text.Building;

namespace ScrubJay.Debugging.Dumping;


public abstract class DisplayDumper<T> : StatefulDumper<IndentedTextBuilder, T>
{
    
}





public abstract class StatefulDumpers<S>
#if NET9_0_OR_GREATER
    where S : allows ref struct
#endif
{
    public abstract StatefulDumper<S, T>? GetDumper<T>()
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
        ;

    public abstract StatefulDumper<S> GetDumper(Type? type);
}

[PublicAPI]
public abstract class StatefulDumper<S>
#if NET9_0_OR_GREATER
    where S : allows ref struct
#endif
{
    public abstract void Dump(ref S state, object? obj);
}

[PublicAPI]
public abstract class StatefulDumper<S, T> : StatefulDumper<S>
#if NET9_0_OR_GREATER
    where S : allows ref struct
    where T : allows ref struct
#endif
{
    public override void Dump(ref S state, object? obj)
    {
        if (obj is T)
        {
            Dump(ref state, ref Anything.UnsafeUnboxRef<T>(obj));
        }
        else
        {
            throw Ex.InvalidOperation();
        }
    }

    public abstract void Dump(ref S state, ref readonly T? value);
}