namespace ScrubJay.Collections.Pooling;

[PublicAPI]
public static class StringBuilderExtensions
{
    private static readonly BoundedConcurrentNest<StringBuilder> _stringBuilderNest = new(
        Environment.ProcessorCount * 2,
        static () => new StringBuilder(),
        static sb => sb.Clear());

    extension(StringBuilder)
    {
        public static StringBuilder Rent() => _stringBuilderNest.Rent();

        public static StringBuilder Rent(int minCapacity)
        {
            var sb = _stringBuilderNest.Rent();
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
            _stringBuilderNest.Return(stringBuilder);
        }

        public void Return()
        {
            _stringBuilderNest.Return(stringBuilder);
        }

        public string ToStringAndReturn()
        {
            string str = stringBuilder?.ToString() ?? "";
            _stringBuilderNest.Return(stringBuilder);
            return str;
        }
    }
}