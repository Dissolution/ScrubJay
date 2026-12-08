using System.CodeDom.Compiler;
using ScrubJay.Comparison;

namespace ScrubJay.Text.Building;

[PublicAPI]
public abstract class FluentIndentedTextBuilder<B> : FluentTextBuilder<B>
    where B : FluentIndentedTextBuilder<B>, new()
{
    protected bool _pendingIndent;
    protected int _currentIndent;
    protected string _currentIndentString = "    ";
    protected string _currentNewLineString = Environment.NewLine;
    private bool _indentAwareWrites = true;

    [NotNull, AllowNull]
    public string CurrentNewLineString
    {
        get => _currentNewLineString;
        set => _currentNewLineString = value ?? Environment.NewLine;
    }

    [NotNull, AllowNull]
    public string CurrentIndentString
    {
        get => _currentIndentString;
        set => _currentIndentString = value ?? "    ";
    }

    public int CurrentIndent
    {
        get => _currentIndent;
        set => _currentIndent = int.Clamp(value, 0, ushort.MaxValue);
    }

    public bool IndentAwareWrites
    {
        get => _indentAwareWrites;
        set => _indentAwareWrites = value;
    }

    protected FluentIndentedTextBuilder()
    {
    }

    protected FluentIndentedTextBuilder(int minCapacity) : base(minCapacity)
    {
    }

    protected virtual void ResolveIndents()
    {
        if (_pendingIndent)
        {
            int spaces = _currentIndent * 4;
            AllocateExactly(spaces).Fill(' ');
            _position += spaces;
            _pendingIndent = false;
        }
    }

    public override void Write(char ch)
    {
        ResolveIndents();
        if (_indentAwareWrites && Relate.Equate(_currentNewLineString, ch))
        {
            return NewLine();
        }
        
        base.Write(ch);
    }

    public override void Write(string? str)
    {
        ResolveIndents();
        base.Write(str);
    }

    public override void Write(text txt)
    {
        ResolveIndents();
        base.Write(txt);
    }

    public override void Write<T>(T? value) where T : default
    {
        ResolveIndents();
        base.Write(value);
    }

    public override void Write<T>(T? value, Constrain.AllowsRefStruct<T> _ = default) where T : default
    {
        ResolveIndents();
        base.Write(value, _);
    }

    public override void WriteFormatted<T>(T? value, string? format, IFormatProvider? provider) where T : default
    {
        ResolveIndents();
        base.WriteFormatted(value, format, provider);
    }

    public override B NewLine()
    {
        ResolveIndents();
        base.Write(_currentNewLineString);
        if (_currentIndent > 0)
            _pendingIndent = true;
        return Self;
    }

    public virtual B Indent()
    {
        _currentIndent++;
        _pendingIndent = true;
        return Self;
    }

    public virtual B Dedent()
    {
        if (_currentIndent <= 0)
            throw Ex.InvalidOperation();
        _currentIndent--;
        if (_currentIndent == 0)
            _pendingIndent = false;
        return Self;
    }

    public B Indented(Action<B>? indentedBuild)
    {
        if (indentedBuild is not null)
        {
            _currentIndent++;
            indentedBuild(Self);
            return Dedent();
        }
        
        return Self;
    }
}