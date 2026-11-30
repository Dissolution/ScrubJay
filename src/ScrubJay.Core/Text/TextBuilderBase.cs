
//

//
//

//
//#region Insertion
//
//    void IList<char>.Insert(int index, char item) => _text.TryInsert(index, item).ThrowIfError();
//
//    public B Insert(Index index, char ch)
//    {
//        _text.TryInsert(index, ch).ThrowIfError();
//        return _builder;
//    }
//
//    public B Insert(Index index, scoped text text)
//    {
//        _text.TryInsertMany(index, text).ThrowIfError();
//        return _builder;
//    }
//
//    public B Insert(Index index, string? str) => Insert(index, str.AsSpan());
//
//#endregion
//
//    public B Allocate(int count, SpanDelegates.ActionS<char> write)
//    {
//        if (count <= 0)
//            return _builder;
//        var span = _text.Allocate(count);
//        write(span);
//        return _builder;
//    }
//
//    public B Repeat(int count, char ch)
//    {
//        if (count <= 0)
//            return _builder;
//        var span = _text.Allocate(count);
//        span.Fill(ch);
//        return _builder;
//    }
//
//    public B Repeat(int count, scoped text text)
//    {
//        int textLength = text.Length;
//        int totalLength = count * textLength;
//        if (totalLength <= 0)
//            return _builder;
//        Span<char> buffer = _text.Allocate(totalLength);
//        int i = 0;
//        do
//        {
//            Notsafe.Text.CopyBlock(text, buffer[i..], textLength);
//            i += textLength;
//        } while (i < totalLength);
//        return _builder;
//    }
//
//    public B RepeatFormat<T>(int count, T? value, string? format = null)
//    {
//        if (count <= 0)
//            return _builder;
//        int start = _text.Count;
//        Append<T>(value, format);
//        int length = _text.Count - start;
//        var formattedSpan = _text.Written[^length..];
//        Debugger.Break();
//        return Repeat(count - 1, formattedSpan);
//    }
//
//
//    public Option<int> TryFindIndex(char ch, bool firstToLast = true, Index? offset = default, IEqualityComparer<char>? charComparer = null)
//        => _text.TryFindIndex(ch, firstToLast, offset, charComparer);
//
//    public Option<int> TryFindIndex(
//        scoped text text,
//        bool firstToLast = true,
//        Index? offset = default,
//        IEqualityComparer<char>? charComparer = null)
//        => _text.TryFindIndex(text, firstToLast, offset, charComparer);
//
//    bool ICollection<char>.Contains(char item) => _text.Contains(item);
//
//    int IList<char>.IndexOf(char item) => _text.TryFindIndex(item).SomeOr(-1);
//
//
//    public bool TryRemoveAt(Index index)
//        => _text.TryRemoveAt(index);
//
//    public bool TryRemoveMany(Range range)
//        => _text.TryRemoveMany(range);
//
//    bool ICollection<char>.Remove(char item)
//    {
//        if (TryFindIndex(item).IsSome(out int index))
//        {
//            return _text.TryRemoveAt(index);
//        }
//        return false;
//    }
//
//    void IList<char>.RemoveAt(int index)
//    {
//        if (!_text.TryRemoveAt(index))
//        {
//            throw new ArgumentOutOfRangeException(nameof(index));
//        }
//    }
//
//    public B RemoveLast(int count)
//    {
//        _text.Count -= count;
//        return _builder;
//    }
//
//

