//// Licensed to the .NET Foundation under one or more agreements.
//// The .NET Foundation licenses this file to you under the MIT license.
//
//using ScrubJay.Collections.Iteration;
//using ScrubJay.Delegates;
//
//namespace ScrubJay.Collections.Pooling;
//
//[PublicAPI]
//[MustDisposeResource]
//[DebuggerDisplay("Count = {Count}")]
//public class PooledVec<T> :
//    IList<T>, IReadOnlyList<T>,
//    ICollection<T>, IReadOnlyCollection<T>,
//    IEnumerable<T>,
//    IDisposable
//{
//    internal T[] _items;
//    internal int _position;
//    internal int _version;
//
//    bool ICollection<T>.IsReadOnly => false;
//
//    public int Count => _position;
//
//    public int Capacity => _items.Length;
//
//    T IReadOnlyList<T>.this[int index]
//    {
//        get => this[index];
//    }
//
//    T IList<T>.this[int index]
//    {
//        get => this[index];
//        set => this[index] = value;
//    }
//
//    public ref T this[int index]
//    {
//        get
//        {
//            _version++;
//            return ref _items[Ensure.Index(index, _position)];
//        }
//    }
//
//    public PooledVec()
//    {
//        _items = [];
//    }
//
//    public PooledVec(int minCapacity)
//    {
//        _items = ArrayPool.Rent<T>(minCapacity);
//    }
//
//    public PooledVec(IEnumerable<T>? items)
//    {
//        if (items is null)
//        {
//            _items = [];
//            return;
//        }
//
//        if (items is ICollection<T> collection)
//        {
//            int count = collection.Count;
//            if (count == 0)
//            {
//                _items = [];
//            }
//            else
//            {
//                _items = ArrayPool.Rent<T>(count);
//                collection.CopyTo(_items, 0);
//                _position = count;
//            }
//        }
//        else
//        {
//            _items = ArrayPool.Rent<T>();
//            using var e = items.GetEnumerator();
//            while (e.MoveNext())
//            {
//                Add(e.Current);
//            }
//        }
//    }
//
//#region Grow
//
//    public int EnsureCapacity(int minCapacity)
//    {
//        if (_items.Length < minCapacity)
//        {
//            GrowTo(minCapacity);
//        }
//
//        return _items.Length;
//    }
//
//    internal void GrowTo(int capacity)
//    {
//        Debug.Assert(capacity > _items.Length);
//        var newArray = ArrayPool.Rent<T>(capacity);
//        _items.AsSpan(0, _position).CopyTo(newArray);
//        var toReturn = Interlocked.Exchange(ref _items, newArray);
//        ArrayPool.Return(toReturn);
//    }
//
//    /// <summary>
//    /// Enlarge this list so it may contain at least <paramref name="insertionCount"/> more elements
//    /// And copy data to their after-insertion positions.
//    /// This method is specifically for insertion, as it avoids 1 extra array copy.
//    /// You should only call this method when Count + insertionCount > Capacity.
//    /// </summary>
//    /// <param name="indexToInsert">Index of the first insertion.</param>
//    /// <param name="insertionCount">How many elements will be inserted.</param>
//    internal void GrowForInsertion(int indexToInsert, int insertionCount = 1)
//    {
//        Debug.Assert(insertionCount > 0);
//
//        int requiredCapacity = checked(_position + insertionCount);
//        int newCapacity = GetNewCapacity(requiredCapacity);
//
//        // Inline and adapt logic from set_Capacity
//
//        T[] newItems = new T[newCapacity];
//        if (indexToInsert != 0)
//        {
//            Array.Copy(_items, newItems, length: indexToInsert);
//        }
//
//        if (_position != indexToInsert)
//        {
//            Array.Copy(_items, indexToInsert, newItems, indexToInsert + insertionCount, _position - indexToInsert);
//        }
//
//        _items = newItems;
//    }
//
//#endregion
//
//#region Create
//
//#region Add
//
//    [MethodImpl(MethodImplOptions.NoInlining)]
//    private void AddWithResize(T item)
//    {
//        Debug.Assert(_position == _items.Length);
//        int size = _position;
//        GrowTo(size + 1);
//        _position = size + 1;
//        _items[size] = item;
//    }
//
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public void Add(T item)
//    {
//        _version++;
//        T[] items = _items;
//        int pos = _position;
//        if ((uint)pos < (uint)items.Length)
//        {
//            _position = pos + 1;
//            items[pos] = item;
//        }
//        else
//        {
//            AddWithResize(item);
//        }
//    }
//
//    public void AddMany(IEnumerable<T>? items)
//    {
//        if (items == null)
//        {
//            return;
//        }
//
//        if (items is ICollection<T> collection)
//        {
//            int count = collection.Count;
//            if (count > 0)
//            {
//                if (_items.Length - _position < count)
//                {
//                    GrowTo(checked(_position + count));
//                }
//
//                collection.CopyTo(_items, _position);
//                _position += count;
//                _version++;
//            }
//        }
//        else
//        {
//            using IEnumerator<T> e = items.GetEnumerator();
//            while (e.MoveNext())
//            {
//                Add(e.Current);
//            }
//        }
//    }
//
//#endregion
//
//#region Insert
//
//    public void Insert(int index, T item)
//    {
//        int offset = Ensure.InsertIndex(index, _position);
//
//        if (_position == _items.Length)
//        {
//            GrowForInsertion(index, 1);
//        }
//        else if (offset < _position)
//        {
//            Array.Copy(_items, index, _items, index + 1, _position - index);
//        }
//
//        _items[index] = item;
//        _position++;
//        _version++;
//    }
//
//    public void InsertMany(int index, IEnumerable<T>? items)
//    {
//        int offset = Ensure.InsertIndex(index, _position);
//        if (items is null)
//            return;
//
//        if (items is ICollection<T> collection)
//        {
//            int count = collection.Count;
//            if (count > 0)
//            {
//                if (_items.Length - _position < count)
//                {
//                    GrowForInsertion(index, count);
//                }
//                else if (index < _position)
//                {
//                    Array.Copy(_items, index, _items, index + count, _position - index);
//                }
//
//                // If we're inserting into self, we want to be able to deal with that.
//                if (ReferenceEquals(this, collection))
//                {
//                    // Copy first part of _items to insert location
//                    Array.Copy(_items, 0, _items, index, index);
//                    // Copy last part of _items back to inserted location
//                    Array.Copy(_items, index + count, _items, index * 2, _position - index);
//                }
//                else
//                {
//                    collection.CopyTo(_items, index);
//                }
//
//                _position += count;
//                _version++;
//            }
//        }
//        else
//        {
//            using IEnumerator<T> en = items.GetEnumerator();
//            while (en.MoveNext())
//            {
//                Insert(index++, en.Current);
//            }
//        }
//    }
//
//#endregion
//
//#endregion
//
//#region Read
//
//    public bool Contains(T item)
//    {
//        return _position != 0 && IndexOf(item) >= 0;
//    }
//
//    public bool Exists(Predicate<T> match)
//        => FindIndex(match) != -1;
//
//    public bool TrueForAll(Predicate<T> match)
//    {
//        if (match == null)
//        {
//            ThrowHelper.ThrowArgumentNullException(ExceptionArgument.match);
//        }
//
//        for (int i = 0; i < _position; i++)
//        {
//            if (!match(_items[i]))
//            {
//                return false;
//            }
//        }
//        return true;
//    }
//
//    public T? Find(Predicate<T> match)
//    {
//        if (match == null)
//        {
//            ThrowHelper.ThrowArgumentNullException(ExceptionArgument.match);
//        }
//
//        for (int i = 0; i < _position; i++)
//        {
//            if (match(_items[i]))
//            {
//                return _items[i];
//            }
//        }
//        return default;
//    }
//
//    public List<T> FindAll(Predicate<T> match)
//    {
//        if (match == null)
//        {
//            ThrowHelper.ThrowArgumentNullException(ExceptionArgument.match);
//        }
//
//        List<T> list = new List<T>();
//        for (int i = 0; i < _position; i++)
//        {
//            if (match(_items[i]))
//            {
//                list.Add(_items[i]);
//            }
//        }
//        return list;
//    }
//
//#region Indexing
//
//    public Option<int> FindIndexOf(
//        T item,
//        bool firstToLast = true,
//        Range? searchRange = null,
//        IEqualityComparer<T>? itemComparer = null)
//    {
//        // resolve the search range
//        if (!searchRange.TryGetOffsetAndLength(_position, out int offset, out int length))
//            return default;
//
//        var slice = _items.AsSpan(offset, length);
//        int i;
//        if (firstToLast)
//        {
//            i = slice.IndexOf(item, itemComparer);
//        }
//        else
//        {
//            i = slice.LastIndexOf(item, itemComparer);
//        }
//        if (i < 0)
//            return default;
//
//        return i + offset;
//    }
//
//    public Option<int> FindIndexOf(
//        scoped ReadOnlySpan<T> items,
//        bool firstToLast = true,
//        Range? searchRange = null,
//        IEqualityComparer<T>? itemComparer = null)
//    {
//        if (items.Length == 0)
//            return 0;
//
//        // resolve the search range
//        if (!searchRange.TryGetOffsetAndLength(_position, out int offset, out int length))
//            return default;
//
//        var slice = _items.AsSpan(offset, length);
//        int i;
//        if (firstToLast)
//        {
//            i = slice.IndexOf(items, itemComparer);
//        }
//        else
//        {
//            i = slice.LastIndexOf(items, itemComparer);
//        }
//
//        if (i < 0)
//            return default;
//
//        return i + offset;
//    }
//
//    public Option<int> FindIndexOfAny(
//        scoped ReadOnlySpan<T> items,
//        bool firstToLast = true,
//        Range? searchRange = null,
//        IEqualityComparer<T>? itemComparer = null)
//    {
//        if (items.Length == 0)
//            return 0;
//
//        // resolve the search range
//        if (!searchRange.TryGetOffsetAndLength(_position, out int offset, out int length))
//            return default;
//
//        var slice = _items.AsSpan(offset, length);
//        int i;
//        if (firstToLast)
//        {
//            i = slice.IndexOfAny(items, itemComparer);
//        }
//        else
//        {
//            i = slice.LastIndexOfAny(items, itemComparer);
//        }
//
//        if (i < 0)
//            return default;
//
//        return i + offset;
//    }
//
//#endregion
//
//
//    public bool TryCopyTo(Span<T> destination)
//    {
//        return _items.AsSpan(0, _position).TryCopyTo(destination);
//    }
//
//    public void CopyTo(Span<T> destination)
//    {
//        _items.AsSpan(0, _position).CopyTo(destination);
//    }
//
//    public Span<T> AsSpan()
//    {
//        _version++;
//        return _items.AsSpan(0, _position);
//    }
//
//    public ReadOnlySpan<T> AsReadOnlySpan()
//    {
//        return _items.AsSpan(0, _position);
//    }
//
//    public T[] ToArray()
//    {
//        if (_position == 0)
//        {
//            return [];
//        }
//
//        T[] array = new T[_position];
//        Array.Copy(_items, array, _position);
//        return array;
//    }
//
//#endregion
//
//#region Update
//
//    public void ForEach(RefAction<T>? action)
//    {
//        if (action is null)
//            return;
//
//        int version = _version;
//
//        for (int i = 0; i < _position; i++)
//        {
//            if (version != _version)
//                break;
//            action(ref _items[i]);
//        }
//
//        if (version != _version)
//            throw Ex.Enumeration.CollectionModified();
//    }
//
//    // Reverses the elements in this list.
//    public void Reverse()
//        => Reverse(0, Count);
//
//    // Reverses the elements in a range of this list. Following a call to this
//    // method, an element in the range given by index and count
//    // which was previously located at index i will now be located at
//    // index index + (index + count - i - 1).
//    //
//    public void Reverse(int index, int count)
//    {
//        if (index < 0)
//        {
//            ThrowHelper.ThrowIndexArgumentOutOfRange_NeedNonNegNumException();
//        }
//
//        if (count < 0)
//        {
//            ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.count, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
//        }
//
//        if (_position - index < count)
//            ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidOffLen);
//
//        if (count > 1)
//        {
//            Array.Reverse(_items, index, count);
//        }
//        _version++;
//    }
//
//    // Sorts the elements in this list.  Uses the default comparer and
//    // Array.Sort.
//    public void Sort()
//        => Sort(0, Count, null);
//
//    // Sorts the elements in this list.  Uses Array.Sort with the
//    // provided comparer.
//    public void Sort(IComparer<T>? comparer)
//        => Sort(0, Count, comparer);
//
//    // Sorts the elements in a section of this list. The sort compares the
//    // elements to each other using the given IComparer interface. If
//    // comparer is null, the elements are compared to each other using
//    // the IComparable interface, which in that case must be implemented by all
//    // elements of the list.
//    //
//    // This method uses the Array.Sort method to sort the elements.
//    //
//    public void Sort(int index, int count, IComparer<T>? comparer)
//    {
//        if (index < 0)
//        {
//            ThrowHelper.ThrowIndexArgumentOutOfRange_NeedNonNegNumException();
//        }
//
//        if (count < 0)
//        {
//            ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.count, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
//        }
//
//        if (_position - index < count)
//            ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidOffLen);
//
//        if (count > 1)
//        {
//            Array.Sort(_items, index, count, comparer);
//        }
//        _version++;
//    }
//
//    public void Sort(Comparison<T> comparison)
//    {
//        if (comparison == null)
//        {
//            ThrowHelper.ThrowArgumentNullException(ExceptionArgument.comparison);
//        }
//
//        if (_position > 1)
//        {
//            ArraySortHelper<T>.Sort(new Span<T>(_items, 0, _position), comparison);
//        }
//        _version++;
//    }
//
//#endregion
//    
//#region Delete
//
//    public void RemoveAt(int index)
//    {
//        int offset = Ensure.Index(index, _position);
//        _position--;
//        if (index < _position)
//        {
//            Array.Copy(_items, offset + 1, _items, offset, _position - offset);
//        }
//
//        if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
//        {
//            _items[_position] = default!;
//        }
//
//        _version++;
//    }
//
//    public void RemoveRange(int index, int count)
//    {
//        if (index < 0)
//        {
//            ThrowHelper.ThrowIndexArgumentOutOfRange_NeedNonNegNumException();
//        }
//
//        if (count < 0)
//        {
//            ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.count, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
//        }
//
//        if (_position - index < count)
//            ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidOffLen);
//
//        if (count > 0)
//        {
//            _position -= count;
//            if (index < _position)
//            {
//                Array.Copy(_items, index + count, _items, index, _position - index);
//            }
//
//            _version++;
//            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
//            {
//                Array.Clear(_items, _position, count);
//            }
//        }
//    }
//
//    //// Removes the first occurrence of the given element, if found.
//    //// The size of the list is decreased by one if successful.
//    //public bool Remove(T item)
//    //{
//    //    int index = IndexOf(item);
//    //    if (index >= 0)
//    //    {
//    //        RemoveAt(index);
//    //        return true;
//    //    }
////
//    //    return false;
//    //}
//
//
//    // This method removes all items which matches the predicate.
//    // The complexity is O(n).
//    public int RemoveAll(Predicate<T>? match)
//    {
//        if (match is null)
//            return 0;
//
//        int freeIndex = 0; // the first free slot in items array
//
//        // Find the first item which needs to be removed.
//        while (freeIndex < _position && !match(_items[freeIndex]))
//            freeIndex++;
//
//        if (freeIndex >= _position)
//            return 0;
//
//        int current = freeIndex + 1;
//        while (current < _position)
//        {
//            // Find the first item which needs to be kept.
//            while (current < _position && match(_items[current]))
//                current++;
//
//            if (current < _position)
//            {
//                // copy item to the free slot.
//                _items[freeIndex++] = _items[current++];
//            }
//        }
//
//        if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
//        {
//            Array.Clear(_items, freeIndex, _position - freeIndex); // Clear the elements so that the gc can reclaim the references.
//        }
//
//        int result = _position - freeIndex;
//        _position = freeIndex;
//        _version++;
//        return result;
//    }
//
//
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public void Clear()
//    {
//        _version++;
//        if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
//        {
//            int pos = _position;
//            _position = 0;
//            if (pos > 0)
//            {
//                Array.Clear(_items, 0, pos);
//            }
//        }
//        else
//        {
//            _position = 0;
//        }
//    }
//
//#endregion
//
//#region Enumeration
//
//    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
//
//    IEnumerator<T> IEnumerable<T>.GetEnumerator()
//    {
//        if (_position == 0)
//            return Iterate.Empty<T>();
//        return GetEnumerator();
//    }
//
//
//    public PooledVecEnumerator GetEnumerator() => new PooledVecEnumerator(this);
//
//#endregion
//
//
//    public struct PooledVecEnumerator : IEnumerator<T>, IEnumerator
//    {
//        private readonly List<T> _list;
//        private readonly int _version;
//
//        private int _index;
//        private T? _current;
//
//        internal PooledVecEnumerator(List<T> list)
//        {
//            _list = list;
//            _version = list._version;
//        }
//
//        public void Dispose()
//        {
//        }
//
//        public bool MoveNext()
//        {
//            List<T> localList = _list;
//
//            if (_version != _list._version)
//            {
//                ThrowHelper.ThrowInvalidOperationException_InvalidOperation_EnumFailedVersion();
//            }
//
//            if ((uint)_index < (uint)localList._size)
//            {
//                _current = localList._items[_index];
//                _index++;
//                return true;
//            }
//
//            _current = default;
//            _index = -1;
//            return false;
//        }
//
//        public T Current => _current!;
//
//        object? IEnumerator.Current
//        {
//            get
//            {
//                if (_index <= 0)
//                {
//                    ThrowHelper.ThrowInvalidOperationException_InvalidOperation_EnumOpCantHappen();
//                }
//
//                return _current;
//            }
//        }
//
//        void IEnumerator.Reset()
//        {
//            if (_version != _list._version)
//            {
//                ThrowHelper.ThrowInvalidOperationException_InvalidOperation_EnumFailedVersion();
//            }
//
//            _index = 0;
//            _current = default;
//        }
//    }
//}