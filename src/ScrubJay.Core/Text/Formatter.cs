

using ScrubJay.Collections.Pooling;

namespace ScrubJay.Text;

[InterpolatedStringHandler]
public ref struct Formatter
{
    private readonly bool _constrained;
    private bool _failed;
    
    private char[]? _rentedCharArray;
    private Span<char> _chars;
    private int _position;

    public Formatter(int literalLength, int formattedCount)
    {
        int capacity = literalLength + (16 * formattedCount);
        if (capacity <= 0)
        {
            _chars = _rentedCharArray = null;
        }
        else
        {
            _chars = _rentedCharArray = BufferedArrayNest<char>.Default.Rent(capacity);
        }
    }
    
    public bool AppendLiteral(string str)
    {
        Debug.Assert(str is not null);
        throw Ex.NotImplemented();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private bool TryGrowAppend(scoped text txt)
    {
        if (_constrained)
        {
            _failed = true;
            return false;
        }

        var newArray = BufferedArrayNest<char>.Default.Rent(_chars.Length * 2);
        _chars.Slice(0, _position).CopyTo(newArray);
        BufferedArrayNest<char>.Default.Return(_rentedCharArray);
        _chars = _rentedCharArray = newArray;
        txt.CopyTo(_chars.Slice(_position));
        _position += txt.Length;
        return true;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped text txt)
    {
        if (_failed)
            return false;
        if (txt.TryCopyTo(_chars.Slice(_position)))
        {
            _position += txt.Length;
            return true;
        }
        return TryGrowAppend(txt);
    }
    
    public override string ToString()
    {
        Debugger.Break();
        return "BREAK";
    }
}