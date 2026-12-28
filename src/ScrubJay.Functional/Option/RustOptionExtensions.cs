namespace ScrubJay.Functional;

[PublicAPI]
public static class RustOptionExtensions
{
    public static ArsOption<Ref<T>> AsRef<T>(this ref Option<T> option)
    {
        throw new NotImplementedException();
    }
}