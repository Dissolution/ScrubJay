namespace ScrubJay.Sandboxes.ConsoleApp.Utilities;

[PublicAPI]
[Flags]
public enum CharInfoColor : byte
{
#pragma warning disable CA1008
    Black = 0b0000,
#pragma warning restore CA1008
    Blue = 0b0001,
    Green = 0b0010,
    Cyan = 0b0011,
    Red = 0b0100,
    Magenta = 0b0101,
    Yellow = 0b0110,
    Gray = 0b0111,
    Bright = 0b1000,
    BrightBlue = 0b1001,
    BrightGreen = 0b1010,
    BrightCyan = 0b1011,
    BrightRed = 0b1100,
    BrightMagenta = 0b1101,
    BrightYellow = 0b1110,
    White = 0b1111,
}