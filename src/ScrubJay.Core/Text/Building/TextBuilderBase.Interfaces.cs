#pragma warning disable CA1033

using System.Buffers;

namespace ScrubJay.Text.Building;

public partial class TextBuilderBase :
    ITextBuilder,
    IBufferWriter<char>,
    IList<char>,
    IReadOnlyList<char>,
    ICollection<char>,
    IReadOnlyCollection<char>,
    IEnumerable<char>,
    IDisposable
{
    int ICollection<char>.Count => Length;

    bool ICollection<char>.IsReadOnly => false;

    int IReadOnlyCollection<char>.Count => Length;

    char IReadOnlyList<char>.this[int index] => this[index];

    char IList<char>.this[int index]
    {
        get => this[index];
        set => this[index] = value;
    }

#region IBufferWriter<char>

    void IBufferWriter<char>.Advance(int count)
    {
        if ((uint)_position + (uint)count > _chars.Length)
            throw new InvalidOperationException($"Cannot advance {count} characters");

        _position += count;
    }

    Memory<char> IBufferWriter<char>.GetMemory(int sizeHint)
    {
        sizeHint = int.Max(sizeHint, 64);
        if (sizeHint + _position > _chars.Length)
        {
            GrowBy(sizeHint);
        }

        return new(_chars, _position, _chars.Length - _position);
    }

    Span<char> IBufferWriter<char>.GetSpan(int sizeHint)
    {
        sizeHint = int.Max(sizeHint, 64);
        if (sizeHint + _position > _chars.Length)
        {
            GrowBy(sizeHint);
        }

        return _chars.Slice(_position, sizeHint);
    }

#endregion

    void ICollection<char>.Add(char item)
    {
        Write(item);
    }

    bool ICollection<char>.Contains(char item)
    {
        return Written.Contains(item);
    }

    bool ICollection<char>.Remove(char item) => throw Ex.NotImplemented();

    int IList<char>.IndexOf(char item)
    {
        return Written.FindIndexOf(item).SomeOr(-1);
    }

    void IList<char>.Insert(int index, char item)
    {
        throw Ex.NotImplemented();
    }

    void IList<char>.RemoveAt(int index)
    {
        throw Ex.NotImplemented();
    }

    void ICollection<char>.Clear()
    {
        _position = 0;
    }

    void ICollection<char>.CopyTo(char[] array, int arrayIndex)
    {
        //Validate.CanCopyTo(array, arrayIndex, _text.Count).ThrowIfError();
        //_ = _text.TryCopyTo(array.AsSpan(arrayIndex));
        throw Ex.NotImplemented();
    }

    IEnumerator IEnumerable.GetEnumerator() => new TextBuilderEnumerator<TextBuilderBase>(this);

    IEnumerator<char> IEnumerable<char>.GetEnumerator() => new TextBuilderEnumerator<TextBuilderBase>(this);
}