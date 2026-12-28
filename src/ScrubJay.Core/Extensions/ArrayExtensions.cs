using ScrubJay.Delegates;

namespace ScrubJay.Extensions;

[PublicAPI]
public static class ArrayExtensions
{
//    extension<T>(T[] array)
//    {
//        [MethodImpl(MethodImplOptions.AggressiveInlining)]
//        internal unsafe void* UnsafeAsVoidPointer() => Unsafe.AsPointer<T>(ref MemoryMarshal.GetArrayDataReference(array));
//
//        [MethodImpl(MethodImplOptions.AggressiveInlining)]
//        internal unsafe void* UnsafeAsVoidPointer(int offset)
//        {
//            return Unsafe.AsPointer<T>(
//                ref Unsafe.Add<T>(
//                    ref MemoryMarshal.GetArrayDataReference(array),
//                    offset));
//        }
//    }

    extension(Array)
    {
    }

    extension<T>(T[]? array)
    {
        public void Fill(T item)
        {
            if (array is not null)
            {
                Array.Fill(array, item);
            }
        }

        public void ForEach(Action<T>? perItem)
        {
            if (array is null || perItem is null)
                return;

            for (var i = 0; i < array.Length; i++)
            {
                perItem(array[i]);
            }
        }

        public void RefEach(RefAction<T>? refItem)
        {
            if (array is null || refItem is null)
                return;

            for (var i = 0; i < array.Length; i++)
            {
                refItem(ref array[i]);
            }
        }

        public Span<T> Slice(int start) => array.AsSpan(start);
        
        public Span<T> Slice(int start, int length) => array.AsSpan(start, length);
        
        public Span<T> Slice(Index start) => array.AsSpan(start);
        
        public Span<T> Slice(Index start, int length)
        {
            if (array is null)
                return[];
            int offset = start.GetOffset(array.Length);
            return array.AsSpan(offset, length);
        }

        public Span<T> Slice(Range range) => array.AsSpan(range);


        public bool TrySlice(int start, out Span<T> slice)
        {
            if (array is not null && (uint)start < (uint)array.Length)
            {
                slice = array.AsSpan(start);
                return true;
            }

            slice = default;
            return false;
        }

        public bool TrySlice(Index start, out Span<T> slice)
        {
            if (array is not null && start.TryGetOffset(array.Length, out var s))
            {
                slice = array.AsSpan(s);
                return true;
            }

            slice = default;
            return false;
        }

        public bool TrySlice(int start, int length, out Span<T> slice)
        {
            if (array is not null && ((uint)start + (uint)length) <= (uint)array.Length)
            {
                slice = array.AsSpan(start, length);
                return true;
            }

            slice = default;
            return false;
        }

        public bool TrySlice(Range range, out Span<T> slice)
        {
            if (array is not null && range.TryGetOffsetAndLength(array.Length, out int offset, out int length))
            {
                slice = array.AsSpan(offset, length);
                return true;
            }

            slice = default;
            return false;
        }

        public bool TrySelfCopy(int sourceIndex, int destIndex, int itemCount)
        {
            return array.TrySlice(sourceIndex, itemCount, out var source)
                && array.TrySlice(destIndex, itemCount, out var destination)
                && source.TryCopyTo(destination);
        }

        public bool TrySelfCopy(Range sourceRange, int destIndex)
        {
            return array.TrySlice(sourceRange, out var source)
                && array.TrySlice(destIndex, out var destination)
                && source.TryCopyTo(destination);
        }

        public bool TrySelfCopy(int sourceIndex, Range dest)
        {
            return array.TrySlice(dest, out var destination)
                && array.TrySlice(sourceIndex, destination.Length, out var source)
                && source.TryCopyTo(destination);
        }
    }


    extension(char[]? characters)
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: NotNullIfNotNull(nameof(characters))]
        public string? AsString()
        {
            if (characters is null)
                return null;
            return new(characters);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: NotNullIfNotNull(nameof(characters))]
        public string? AsString(int start)
        {
            if (characters is null)
                return null;
            return new(characters, start, characters.Length - start);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: NotNullIfNotNull(nameof(characters))]
        public string? AsString(Index start)
        {
            if (characters is null)
                return null;
            int offset = start.GetOffset(characters.Length);
            return new(characters, offset, characters.Length - offset);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: NotNullIfNotNull(nameof(characters))]
        public string? AsString(int start, int length)
        {
            if (characters is null)
                return null;
            return new(characters, start, length);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: NotNullIfNotNull(nameof(characters))]
        public string? AsString(Index start, int length)
        {
            if (characters is null)
                return null;
            int offset = start.GetOffset(characters.Length);
            return new(characters, offset, length);
        }
    }
}