namespace ScrubJay.Reflection.Shaping;

[PublicAPI]
public static class ClayTypes
{
    [StructLayout(LayoutKind.Auto, Size = 0, Pack = 0)]
    public readonly struct NoInstance
    {
        public static NoInstance Default;
    }

    [StructLayout(LayoutKind.Auto, Size = 0, Pack = 0)]
    public readonly struct Void;
}