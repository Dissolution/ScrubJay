namespace ScrubJay.Extensions;

[PublicAPI]
public static class ObjectExtensions
{
    extension(object? obj)
    {
        public bool Is(Type? type)
        {
            if (obj is null)
                return type is null;
            return obj.GetType().IsAssignableTo(type);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Is<T>([MaybeNullWhen(false)] out T? value)
        {
            if (obj is T typed)
            {
                value = typed;
                return true;
            }

            value = default;
            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Option<T> Is<T>()
        {
            if (obj is T value)
                return value;
            return default;
        }
    }
}