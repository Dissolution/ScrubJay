using System.Drawing;
using CommunityToolkit.HighPerformance;
using ScrubJay.Delegates;
using ScrubJay.Enums;
using ScrubJay.Errors;
using ScrubJay.Functional;
using ScrubJay.Generics;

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

    public string Title
    {
        get => Console.Title;
        set => Console.Title = value;
    }

    public CharInfoColor DefaultForegroundColor { get; set; }
    public CharInfoColor DefaultBackgroundColor { get; set; }

    public SizeI16 Size { get; private set; }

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

    public ref CharInfo this[PointI16 pt]
    {
        get
        {
            int offset = GetOffset(pt);
            return ref _charBuffer[offset];
        }
    }

    public Span2D<CharInfo> Cells => new Span2D<CharInfo>(_charBuffer, Size.Height, Size.Width);

    private FastConsole(Mutex consoleMutex)
    {
        _consoleMutex = consoleMutex;
        DefaultForegroundColor = (CharInfoColor)Console.ForegroundColor;
        DefaultBackgroundColor = (CharInfoColor)Console.BackgroundColor;
    }

    private int GetOffset(PointI16 coord)
    {
        int offset = coord.X + (Size.Width * coord.Y);
        if ((uint)offset <= (uint)_charBuffer.Length)
            return offset;
        throw Ex.Operation("Invalid Coord");
    }

    private int GetOffset(int x, int y)
    {
        int offset = x + (Size.Width * y);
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
        Size = new SizeI16((short)Console.BufferWidth, (short)Console.BufferHeight);
        _charBuffer = new CharInfo[Size.Area];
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
            if (coord.Y == (this.Size.Height - 1))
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

    public void DrawBuffer()
    {
        RectI16 rect = new(PointI16.Zero, this.Size);

        _ = NativeMethods.WriteConsoleOutput(_consoleHandle, _charBuffer, Size, PointI16.Zero, ref rect);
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