namespace ScrubJay.Extensions;

[PublicAPI]
public static class Int128Extension
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_lower")]
    private static extern ref readonly ulong Int128LowerField(ref readonly Int128 i128);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_upper")]
    private static extern ref readonly ulong Int128UpperField(ref readonly Int128 i128);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_lower")]
    private static extern ref readonly ulong UInt128LowerField(ref readonly UInt128 u128);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_upper")]
    private static extern ref readonly ulong UInt128UpperField(ref readonly UInt128 u128);


    extension(ref readonly Int128 i128)
    {
        public ulong Lower => Int128LowerField(in i128);
        public ulong Upper => Int128UpperField(in i128);
    }

    extension(ref readonly UInt128 u128)
    {
        public ulong Lower => UInt128LowerField(in u128);
        public ulong Upper => UInt128UpperField(in u128);
    }
}