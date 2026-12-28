#pragma warning disable CA1008, CA1028

namespace ScrubJay.Sandboxes.ConsoleApp.Utilities;

/// <summary>
/// 
/// </summary>
/// <seealso href="https://learn.microsoft.com/en-us/windows/console/getstdhandle"/>
[PublicAPI]
public enum StdDeviceHandle : uint
{
    InputHandle = unchecked((uint.MinValue - 10)),
    OutputHandle = unchecked((uint.MinValue - 11)),
    ErrorHandle = unchecked((uint.MinValue - 12)),
}