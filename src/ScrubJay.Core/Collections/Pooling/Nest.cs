namespace ScrubJay.Collections.Pooling;

[PublicAPI]
public abstract class Nest<I>
    where I : class
{
    public abstract I Rent();

#pragma warning disable CA1716
    public abstract void Return(I? instance);
#pragma warning restore CA1716
}