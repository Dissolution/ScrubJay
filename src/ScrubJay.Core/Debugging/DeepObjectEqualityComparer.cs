using ScrubJay.Collections;

namespace ScrubJay.Debugging;

public sealed class DeepObjectEqualityComparer : IEqualityComparer<object>, IEqualityComparer
{
    private static readonly ConcurrentTypeDictionary<Func<object?, object?, bool>> _cache = [];

    private static Func<object?, object?, bool> CreateEquate(Type type)
    {
        // see if Type has a Equals(self) method
        throw Ex.NotImplemented();
    }

    private static Func<object?, object?, bool> GetEquate(Type type)
    {
        return _cache.GetOrAdd(type, CreateEquate);
    }

    bool IEqualityComparer<object>.Equals(object? x, object? y) => throw new NotImplementedException();

    int IEqualityComparer<object>.GetHashCode(object obj) => throw new NotImplementedException();

    bool IEqualityComparer.Equals(object? x, object? y) => throw new NotImplementedException();

    int IEqualityComparer.GetHashCode(object obj) => throw new NotImplementedException();
}