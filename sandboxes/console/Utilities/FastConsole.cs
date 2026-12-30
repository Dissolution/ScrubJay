using CommunityToolkit.HighPerformance;
using ScrubJay.Delegates;
using ScrubJay.Enums;
using ScrubJay.Errors;
using ScrubJay.Extensions;
using ScrubJay.Functional;
using ScrubJay.Generics;
using ScrubJay.Memory;

namespace ScrubJay.Sandboxes.ConsoleApp.Utilities;

[PublicAPI]
public sealed class FastConsole : IDisposable
{
    public static Result<FastConsole, Exception> TryCreate()
    {
        if (!OperatingSystem.IsWindows())
            return new InvalidOperationException();

        Mutex? consoleMutex = null;
        try
        {
            consoleMutex = new Mutex(initiallyOwned: true, name: "SystemConsoleMutex", out bool createdNew);
            if (!createdNew)
                return Ex.Operation("A mutex lock on System.Console already exists");

            if (!consoleMutex.WaitOne(0, false))
                return Ex.Operation("Could not acquire a Mutex lock on System.Console");
        }
        catch (Exception ex)
        {
            Anything.Dispose(ref consoleMutex);
            return ex;
        }

        return new FastConsole(consoleMutex);
    }


    private Mutex? _consoleMutex;
    private IntPtr _consoleHandle;
    private CharInfo[] _charBuffer;

    private PointI16 _location = PointI16.Zero;
    private int _width;
    private SizeI16 _size;
    private RectI16 _rect;

    public string Title
    {
        get => Console.Title;
        set => Console.Title = value;
    }

    public CharInfoColor DefaultForegroundColor { get; set; }
    public CharInfoColor DefaultBackgroundColor { get; set; }

    public CharInfoColor ForegroundColor
    {
        get => (CharInfoColor)Console.ForegroundColor;
        set => Console.ForegroundColor = (ConsoleColor)value;
    }

    public CharInfoColor BackgroundColor
    {
        get => (CharInfoColor)Console.BackgroundColor;
        set => Console.BackgroundColor = (ConsoleColor)value;
    }

    public int Height => _size.Height;
    public int Width => _size.Width;

    public ref CharInfo this[PointI16 pt]
    {
        get
        {
            int offset = GetOffset(pt);
            return ref _charBuffer[offset];
        }
    }

    public Span<CharInfo> Cells => new Span<CharInfo>(_charBuffer);
    public Span2D<CharInfo> Cells2D => new Span2D<CharInfo>(_charBuffer, height: Height, width: Width);

    private FastConsole(Mutex consoleMutex)
    {
        _consoleMutex = consoleMutex;
        DefaultForegroundColor = (CharInfoColor)Console.ForegroundColor;
        DefaultBackgroundColor = (CharInfoColor)Console.BackgroundColor;
    }

    private int GetOffset(PointI16 coord)
    {
        int offset = coord.X + (_width * coord.Y);
        if ((uint)offset <= (uint)_charBuffer.Length)
            return offset;
        throw Ex.Operation("Invalid Coord");
    }

    private int GetOffset(int x, int y)
    {
        int offset = x + (_width * y);
        if ((uint)offset <= (uint)_charBuffer.Length)
            return offset;
        throw Ex.Operation("Invalid Coord");
    }

    public void Initialize()
    {
        Console.OutputEncoding = Encoding.Unicode;
        Console.CursorVisible = false;

        _consoleHandle = NativeMethods.GetStdHandle(StdDeviceHandle.OutputHandle);
        IntPtr window = NativeMethods.GetConsoleWindow();
        NativeMethods.ShowWindow(window, CmdShow.ShowMaximized);
        _width = Console.BufferWidth;
        _size = new((short)Console.BufferWidth, (short)Console.BufferHeight);
        _rect = new(PointI16.Zero, _size);
        _charBuffer = new CharInfo[Width*Height];
    }

    public CharInfo GetChar(PointI16 coord)
    {
        int offset = GetOffset(coord);
        if ((uint)offset >= (uint)_charBuffer.Length)
            throw Ex.Arg(coord);

        return _charBuffer[offset];
    }

    public void SetChar(PointI16 coord, CharInfo charInfo)
    {
        int offset = GetOffset(coord);
        if ((uint)offset >= (uint)_charBuffer.Length)
            throw Ex.Arg(coord);

        _charBuffer[offset] = charInfo;

        if (charInfo.Attributes.HasFlags(CharInfoAttributes.CommonLvbUnderscore))
        {
            charInfo.Attributes.RemoveFlag(CharInfoAttributes.CommonLvbUnderscore);
            if (coord.Y == (Height - 1))
                throw Ex.Operation();

            offset = GetOffset(coord.X, coord.Y + 1);
            _charBuffer[offset].Attributes.AddFlag(CharInfoAttributes.CommonLvbGridHorizontal);
        }
    }

    public void SetChar(PointI16 coord, char ch)
    {
        int offset = GetOffset(coord);
        if ((uint)offset >= (uint)_charBuffer.Length)
            throw Ex.Arg(coord);
        _charBuffer[offset].UnicodeChar = ch;
    }

    public void Fill(CharInfo charInfo)
    {
        for (var i = 0; i < _charBuffer.Length; i++)
        {
            _charBuffer[i] = charInfo;
        }
    }

    public void Fill(char ch, CharInfoColors colors)
    {
        for (var i = 0; i < _charBuffer.Length; i++)
        {
            ref var info = ref _charBuffer[i];
            info.UnicodeChar = ch;
            info.Colors = colors;
        }
    }

    public void ForEach(RefAction<CharInfo> action)
    {
        if (action is null)
            return;
        
        var buffer = _charBuffer;
        for (var i = 0; i < buffer.Length; i++)
        {
            action(ref buffer[i]);
        }
    }

    public void Clear()
    {
        CharInfo charInfo = new(' ', DefaultForegroundColor, DefaultBackgroundColor);
        Fill(charInfo);
    }

    public void Flush()
    {
        _ = NativeMethods.WriteConsoleOutput(_consoleHandle, _charBuffer, _size, _location, ref _rect);
    }

    public void Dispose()
    {
        var mutex = Interlocked.Exchange(ref _consoleMutex, null);
        if (mutex is not null)
        {
            mutex.ReleaseMutex();
            mutex.Close();
            mutex.Dispose();
        }
    }
}