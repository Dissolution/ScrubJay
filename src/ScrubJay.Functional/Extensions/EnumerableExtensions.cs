namespace ScrubJay.Functional.Extensions;

[PublicAPI]
public static class EnumerableExtensions
{
    extension<T>(IEnumerable<T>? enumerable)
    {
        public IEnumerable<N> SelectWhere<N>(Func<T, Option<N>>? selectWhere)
        {
            if (enumerable is null || selectWhere is null)
                yield break;

            Option<N> option;
            foreach (var value in enumerable)
            {
                option = selectWhere(value);
                if (option._isSome)
                    yield return option._value!;
            }
        }

        public IEnumerable<N> SelectWhere<N, E>(Func<T, Result<N, E>>? selectWhere)
        {
            if (enumerable is null || selectWhere is null)
                yield break;

            Result<N, E> result;
            foreach (var value in enumerable)
            {
                result = selectWhere(value);
                if (result._isOk)
                    yield return result._value!;
            }
        }
    }

    extension<E, T>(ref E enumerator)
        where E : struct, IEnumerator<T>
#if NET9_0_OR_GREATER
        , allows ref struct
#endif
    {
        public Option<T> Next()
        {
            if (enumerator.MoveNext())
            {
                return enumerator.Current;
            }
            return default;
        }
    }

    extension<E, T>(E enumerator)
        where E : class, IEnumerator<T>
    {
        public Option<T> Next()
        {
            if (enumerator.MoveNext())
            {
                return enumerator.Current;
            }
            return default;
        }
    }
}