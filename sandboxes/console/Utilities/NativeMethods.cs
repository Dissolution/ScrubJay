using Microsoft.Win32.SafeHandles;

namespace ScrubJay.Sandboxes.ConsoleApp.Utilities;

/* Defs: -- https://learn.microsoft.com/en-us/openspecs/windows_protocols/ms-dtyp/432cd7e7-6276-4c82-87fc-50bbcbd5ffa0
 * WORD     - 16-bit unsigned integer (0-65535)
 * DWORD    - 32-bit unsigned integer
 * CHAR     - 8-bite ANSI character
 * WCHAR    - 16-bit Unicode character
 * SHORT    - 16-bit signed integer
 * INT      - 32-bit signed integer
 */

internal static partial class NativeMethods
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="hConsoleOutput">
    /// A handle to the console screen buffer.
    /// </param>
    /// <param name="lpBuffer">
    /// The data to be written to the console screen buffer.
    /// This pointer is treated as the origin of a two-dimensional array of CHAR_INFO structures whose size is specified by the dwBufferSize parameter.
    /// </param>
    /// <param name="dwBufferSize">
    /// The size of the buffer pointed to by the lpBuffer parameter, in character cells. The X member of the COORD structure is the number of columns; the Y member is the number of rows.
    /// </param>
    /// <param name="dwBufferCoord">
    /// The coordinates of the upper-left cell in the buffer pointed to by the lpBuffer parameter. The X member of the COORD structure is the column, and the Y member is the row.
    /// </param>
    /// <param name="lpWriteRegion">
    /// A pointer to a SMALL_RECT structure. On input, the structure members specify the upper-left and lower-right coordinates of the console screen buffer rectangle to write to. On output, the structure members specify the actual rectangle that was used.
    /// </param>
    /// <returns>
    /// If the function succeeds, the return value is nonzero.
    /// If the function fails, the return value is zero. To get extended error information, call GetLastError.
    /// </returns>
    /// <seealso href="https://learn.microsoft.com/en-us/windows/console/writeconsoleoutput"/>
//    [LibraryImport("kernel32.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
//    [return: MarshalAs(UnmanagedType.Bool)]
//    public static partial bool WriteConsoleOutput(
//        IntPtr hConsoleOutput,
//        [In] CharInfo[] lpBuffer,
//        SizeI16 dwBufferSize,
//        PointI16 dwBufferCoord,
//        ref RectI16 lpWriteRegion);
    [DllImport(dllName: "kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool WriteConsoleOutput(
        IntPtr hConsoleOutput,
        [In] CharInfo[] lpBuffer,
        SizeI16 dwBufferSize,
        PointI16 dwBufferCoord,
        ref RectI16 lpWriteRegion);

    /// <summary>
    /// Sets the specified window's show state.
    /// </summary>
    /// <param name="hWnd">
    /// A handle to the window.
    /// </param>
    /// <param name="cmdShow">
    /// Controls how the window is to be shown. This parameter is ignored the first time an application calls ShowWindow, if the program that launched the application provides a STARTUPINFO structure.
    /// </param>
    /// <returns>
    /// If the window was previously visible, the return value is nonzero.
    /// If the window was previously hidden, the return value is zero.
    /// </returns>
    /// <seealso href="https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-showwindow"/>
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool ShowWindow(IntPtr hWnd, CmdShow cmdShow);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    /// <seealso href="https://learn.microsoft.com/en-us/windows/console/getconsolewindow"/>
    [DllImport("kernel32.dll")]
    public static extern IntPtr GetConsoleWindow();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="stdHandle"></param>
    /// <returns></returns>
    /// <seealso href="https://learn.microsoft.com/en-us/windows/console/getstdhandle"/>
    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern IntPtr GetStdHandle(StdDeviceHandle stdHandle);
}