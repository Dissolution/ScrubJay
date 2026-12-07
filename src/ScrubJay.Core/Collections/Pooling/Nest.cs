namespace ScrubJay.Collections.Pooling;

[PublicAPI]
public abstract class Nest<I>
    where I : class
{
    public abstract I Rent();
    public abstract void Return(I? instance);
}