using ScrubJay.Generics;

namespace ScrubJay.Functional;

[PublicAPI]
public static class RefExtensions
{
#region Comparision1

    extension<T>(Ref<T>)
        where T : IComparable<T>
    {
        public static bool operator >(Ref<T> left, Ref<T> right) => left.CompareTo(right) > 0;
        public static bool operator >=(Ref<T> left, Ref<T> right) => left.CompareTo(right) >= 0;
        public static bool operator <(Ref<T> left, Ref<T> right) => left.CompareTo(right) < 0;
        public static bool operator <=(Ref<T> left, Ref<T> right) => left.CompareTo(right) <= 0;

        public static bool operator >(Ref<T> left, T? right) => left.CompareTo(right) > 0;
        public static bool operator >=(Ref<T> left, T? right) => left.CompareTo(right) >= 0;
        public static bool operator <(Ref<T> left, T? right) => left.CompareTo(right) < 0;
        public static bool operator <=(Ref<T> left, T? right) => left.CompareTo(right) <= 0;
    }

    extension<T>(Ref<T> reference)
        where T : IComparable<T>
    {
        public int CompareTo(Ref<T> other)
        {
            return Comparer<T>.Default.Compare(reference.Value, other.Value);
        }

        public int CompareTo(T? other)
        {
            return Comparer<T>.Default.Compare(reference.Value, other);
        }
    }

#endregion

#region Formatting

    extension<T>(Ref<T> reference)
        where T : IFormattable
    {
        public string ToString(string? format, IFormatProvider? provider = null)
        {
            return $"ref {TypeAlias.For<T>(reference.Value)} `{reference.Value?.ToString(format, provider)}`";
        }
    }

#endregion
}