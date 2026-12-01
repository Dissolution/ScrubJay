//namespace ScrubJay.Collections;
//
//public interface IArrayEnumerable<TItem, TIndex> :
//    IEnumerable<TItem>, IEnumerable
//{
//    (TIndex, TIndex) Bounds { get; }
//
//    ref TItem this[TIndex index] { get; }
//}
//
//public interface IArrayEnumerator<TItem, TIndex> : IEnumerator<TItem>, IEnumerator, IDisposable
//{
//    TItem IEnumerator<TItem>.Current => this.Item;
//
//    object? IEnumerator.Current => (object?)this.Item;
//
//    void IDisposable.Dispose()
//    {
//        // do nothing
//    }
//
//    TIndex Index { get; set; }
//
//    ref TItem Item { get; }
//}
//
//public struct PooledVecEnumerator : IEnumerator<T>, IEnumerator
//{
//    private readonly List<T> _list;
//    private readonly int _version;
//
//    private int _index;
//    private T? _current;
//
//    internal PooledVecEnumerator(List<T> list)
//    {
//        _list = list;
//        _version = list._version;
//    }
//
//    public void Dispose()
//    {
//    }
//
//    public bool MoveNext()
//    {
//        List<T> localList = _list;
//
//        if (_version != _list._version)
//        {
//            ThrowHelper.ThrowInvalidOperationException_InvalidOperation_EnumFailedVersion();
//        }
//
//        if ((uint)_index < (uint)localList._size)
//        {
//            _current = localList._items[_index];
//            _index++;
//            return true;
//        }
//
//        _current = default;
//        _index = -1;
//        return false;
//    }
//
//    public T Current => _current!;
//
//    object? IEnumerator.Current
//    {
//        get
//        {
//            if (_index <= 0)
//            {
//                ThrowHelper.ThrowInvalidOperationException_InvalidOperation_EnumOpCantHappen();
//            }
//
//            return _current;
//        }
//    }
//
//    void IEnumerator.Reset()
//    {
//        if (_version != _list._version)
//        {
//            ThrowHelper.ThrowInvalidOperationException_InvalidOperation_EnumFailedVersion();
//        }
//
//        _index = 0;
//        _current = default;
//    }
//}