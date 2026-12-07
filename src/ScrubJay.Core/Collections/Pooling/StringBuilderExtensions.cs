namespace ScrubJay.Collections.Pooling;

[PublicAPI]
public static class StringBuilderExtensions
{
    private static readonly BoundedConcurrentNest<StringBuilder> _nest = new(
        Environment.ProcessorCount * 2,
        static () => new StringBuilder(),
        static sb => sb.Clear());

    extension(StringBuilder)
    {
        public static StringBuilder Rent() => _nest.Rent();

        public static StringBuilder Rent(int minCapacity)
        {
            var sb = _nest.Rent();
            if (sb.Capacity < minCapacity)
            {
                _ = sb.EnsureCapacity(minCapacity);
            }

            return sb;
        }
    }

    extension(StringBuilder? stringBuilder)
    {
        public void Dispose()
        {
            _nest.Return(stringBuilder);
        }

        public void Return()
        {
            _nest.Return(stringBuilder);
        }

        public string ToStringAndReturn()
        {
            string str = stringBuilder?.ToString() ?? "";
            _nest.Return(stringBuilder);
            return str;
        }
    }
}