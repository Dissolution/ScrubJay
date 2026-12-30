using System.ComponentModel;
using System.Drawing;
using System.Linq.Expressions;

namespace ScrubJay.Text;

[Union]
public struct TextTemplatePart : IUnion
{
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public object? Value { get; }

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool HasValue => Value is not null;
    
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool TryGetValue(out char ch)
    {
        return this.Value.Is(out ch);
    }
    
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool TryGetValue([NotNullWhen(true)] out string? str)
    {
        return this.Value.Is(out str);
    }
    
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool TryGetValue([NotNullWhen(true)] out object? obj)
    {
        obj = this.Value;
        return obj is not null;
    }
    
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool TryGetValue(out ValueTuple<object?> tuple)
    {
        return this.Value.Is(out tuple);
    }
    
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool TryGetValue(out (object? Obj, string? Format) tuple)
    {
        return this.Value.Is(out tuple);
    }
    
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool TryGetValue(out (object? Obj, string? Format, IFormatProvider? Provider) tuple)
    {
        return this.Value.Is(out tuple);
    }
    
    public TextTemplatePart(char ch)
    {
        Value = ch;
    }

    public TextTemplatePart(string? str)
    {
        Value = str;
    }

    public TextTemplatePart(object? obj)
    {
        Value = obj;
    }
    
    public TextTemplatePart(ValueTuple<object> tuple)
    {
        Value = tuple;
    }

    public TextTemplatePart((object? Obj, string? Format) tuple)
    {
        Value = tuple;
    }
    
    public TextTemplatePart((object? Obj, string? Format, IFormatProvider? provider) tuple)
    {
        Value = tuple;
    }
}



public class TextTemplate<T>
{



    public string ToString(T? instance)
    {
        throw Ex.NotImplemented();
    }

    public string ToString(T? instance, string? format, IFormatProvider? provider = null)
    {
        throw Ex.NotImplemented();
    }

    public bool TryFormat(T? instance, Span<char> destination, out int charsWritten, text format = default, IFormatProvider? provider = default)
    {
        throw Ex.NotImplemented();
    }

    public Result<T, Exception> TryParse(text txt, IFormatProvider? provider = null)
    {
        throw Ex.NotImplemented();
    }
}