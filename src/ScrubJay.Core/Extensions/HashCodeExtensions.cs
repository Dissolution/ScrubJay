namespace ScrubJay.Extensions;

[PublicAPI]
public static class HashCodeExtensions
{
    private static readonly int _nullHash = HashCode.Combine<object?>(null);
    private static readonly int _emptyHash = new HashCode().ToHashCode();

    extension(HashCode)
    {
        public static int NullHash => _nullHash;

        public static int EmptyHash => _emptyHash;

        [OverloadResolutionPriority(80)]
        public static int Combine<T>(params ReadOnlySpan<T> values)
        {
            int length = values.Length;
            if (length == 0)
                return _emptyHash;
            if (length == 1)
                return HashCode.Combine(values[0]);
            if (length == 2)
                return HashCode.Combine(values[0], values[1]);
            if (length == 3)
                return HashCode.Combine(values[0], values[1], values[2]);
            if (length == 4)
                return HashCode.Combine(values[0], values[1], values[2], values[3]);
            if (length == 5)
                return HashCode.Combine(values[0], values[1], values[2], values[3], values[4]);
            if (length == 6)
                return HashCode.Combine(values[0], values[1], values[2], values[3], values[4], values[5]);
            if (length == 7)
                return HashCode.Combine(values[0], values[1], values[2], values[3], values[4], values[5], values[6]);
            if (length == 8)
                return HashCode.Combine(values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7]);
            var hasher = new HashCode();
            for (int i = 0; i < length; i++)
            {
                hasher.Add<T>(values[i]);
            }
            return hasher.ToHashCode();
        }
        
        /// <summary>
        /// Gets a hashcode generated from all the <typeparamref name="T"/> items in a <see cref="Span{T}"/> according to an <see cref="IEqualityComparer{T}"/>.
        /// </summary>
        public static int Combine<T>(scoped ReadOnlySpan<T> span, IEqualityComparer<T>? comparer)
        {
            var hasher = new HashCode();
            hasher.AddMany<T>(span, comparer);
            return hasher.ToHashCode();
        }

        [OverloadResolutionPriority(100)]
        public static int Combine<T>(T[]? values)
        {
            if (values is null)
                return _nullHash;
            int length = values.Length;
            if (length == 0)
                return _emptyHash;
            if (length == 1)
                return HashCode.Combine(values[0]);
            if (length == 2)
                return HashCode.Combine(values[0], values[1]);
            if (length == 3)
                return HashCode.Combine(values[0], values[1], values[2]);
            if (length == 4)
                return HashCode.Combine(values[0], values[1], values[2], values[3]);
            if (length == 5)
                return HashCode.Combine(values[0], values[1], values[2], values[3], values[4]);
            if (length == 6)
                return HashCode.Combine(values[0], values[1], values[2], values[3], values[4], values[5]);
            if (length == 7)
                return HashCode.Combine(values[0], values[1], values[2], values[3], values[4], values[5], values[6]);
            if (length == 8)
                return HashCode.Combine(values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7]);
            var hasher = new HashCode();
            for (int i = 0; i < length; i++)
            {
                hasher.Add<T>(values[i]);
            }
            return hasher.ToHashCode();
        }
        
        /// <summary>
        /// Gets a hashcode generated from all the <typeparamref name="T"/> items in a <see cref="Array">T[]</see> according to an <see cref="IEqualityComparer{T}"/>.
        /// </summary>
        public static int Combine<T>(T[]? array, IEqualityComparer<T?>? comparer)
        {
            if (array is null)
                return _nullHash;
            var hasher = new HashCode();
            hasher.AddMany<T>(array, comparer);
            return hasher.ToHashCode();
        }
        
        /// <summary>
        /// Gets a hashcode generated from all the <typeparamref name="T"/> values in an <see cref="IEnumerable{T}"/>.
        /// </summary>
        public static int Combine<T>(IEnumerable<T>? enumerable)
        {
            if (enumerable is null)
                return _nullHash;
            var hasher = new HashCode();
            hasher.AddMany<T>(enumerable);
            return hasher.ToHashCode();
        }
        
        /// <summary>
        /// Gets a hashcode generated from all the <typeparamref name="T"/> values in an <see cref="IEnumerable{T}"/> according to an <see cref="IEqualityComparer{T}"/>.
        /// </summary>
        public static int Combine<T>(IEnumerable<T>? enumerable, IEqualityComparer<T?>? comparer)
        {
            if (enumerable is null)
                return _nullHash;
            var hasher = new HashCode();
            hasher.AddMany<T>(enumerable, comparer);
            return hasher.ToHashCode();
        }
    }

    extension(ref HashCode hasher)
    {
        [OverloadResolutionPriority(100)]
        public void AddMany<T>(T[]? values)
        {
            if (values is null)
            {
                hasher.Add<object?>(null);
            }
            else
            {
                foreach (var value in values)
                {
                    hasher.Add<T>(value);
                }
            }
        }
        
        /// <summary>
        /// Adds the hashcodes generated by a <paramref name="comparer"/> for the given <paramref name="values"/> to this <see cref="HashCode"/>
        /// </summary>
        public void AddMany<T>(T[]? values, IEqualityComparer<T>? comparer)
        {
            if (values is null)
                return;
            foreach (var value in values)
            {
                hasher.Add<T>(value, comparer);
            }
        }

        [OverloadResolutionPriority(75)]
        public void AddMany<T>(params ReadOnlySpan<T> values)
        {
            foreach (var value in values)
            {
                hasher.Add<T>(value);
            }
        }
        
        /// <summary>
        /// Adds the hashcodes generated by a <paramref name="comparer"/> for the given <paramref name="values"/> to this <see cref="HashCode"/>
        /// </summary>
        public void AddMany<T>(scoped ReadOnlySpan<T> values, IEqualityComparer<T>? comparer)
        {
            foreach (var value in values)
            {
                hasher.Add<T>(value, comparer);
            }
        }
        
        [OverloadResolutionPriority(25)]
        public void AddMany<T>(IEnumerable<T>? values)
        {
            if (values is null)
            {
                hasher.Add<object?>(null);
            }
            else
            {
                foreach (var value in values)
                {
                    hasher.Add<T>(value);
                }
            }
        }
        
        /// <summary>
        /// Adds the hashcodes generated by a <paramref name="comparer"/> for the given <paramref name="values"/> to this <see cref="HashCode"/>
        /// </summary>
        public void AddMany<T>(IEnumerable<T>? values, IEqualityComparer<T>? comparer)
        {
            if (values is null)
                return;
            foreach (var value in values)
            {
                hasher.Add<T>(value, comparer);
            }
        }
    }
}