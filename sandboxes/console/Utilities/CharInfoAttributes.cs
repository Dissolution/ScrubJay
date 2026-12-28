#pragma warning disable CA1028 // Enum Storage should be Int32

namespace ScrubJay.Sandboxes.ConsoleApp.Utilities;

/// <summary>
/// A <see cref="CharInfo"/>'s Attributes.
/// </summary>
/// <seealso href="https://learn.microsoft.com/en-us/windows/console/char-info-str"/>
[Flags]
public enum CharInfoAttributes : ushort
{
    /// <summary>
    /// Text color contains blue.
    /// </summary>
    ForegroundBlue = 0x0001,
    /// <summary>
    /// Text color contains green.
    /// </summary>    
    ForegroundGreen = 0x0002,
    /// <summary>
    /// Text color contains red.
    /// </summary>
    ForegroundRed = 0x0004,
    /// <summary>
    /// Text color is intensified.
    /// </summary>
    ForegroundIntensity = 0x0008,
    /// <summary>
    /// Background color contains blue.
    /// </summary>
    BackgroundBlue = 0x0010,
    /// <summary>
    ///  Background color contains green.
    /// </summary>
    BackgroundGreen = 0x0020,
    /// <summary>
    ///  Background color contains red.
    /// </summary>
    BackgroundRed = 0x0040,
    /// <summary>
    /// Background color is intensified.
    /// </summary>
    BackgroundIntensity = 0x0080,
    /// <summary>
    /// Leading byte.
    /// </summary>
    CommonLvbLeadingByte = 0x0100,
    /// <summary>
    /// Trailing byte.
    /// </summary>
    CommonLvbTrailingByte = 0x0200,
    /// <summary>
    /// Top horizontal.
    /// </summary>
    CommonLvbGridHorizontal = 0x0400,
    /// <summary>
    /// Left vertical.
    /// </summary>
    CommonLvbGridLVertical = 0x0800,
    /// <summary>
    /// Right vertical.
    /// </summary>
    CommonLvbGridRVertical = 0x1000,
    /// <summary>
    /// Reverse foreground and background attribute.
    /// </summary>
    CommonLvbReverseVideo = 0x4000,
    /// <summary>
    /// Underscore.
    /// </summary>
    CommonLvbUnderscore = 0x8000,
}