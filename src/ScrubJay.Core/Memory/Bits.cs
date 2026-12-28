namespace ScrubJay.Memory;

/// <summary>
/// 
/// </summary>
/// <seealso href="https://stackoverflow.com/a/47990"/>
[PublicAPI]
public static class Bits
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Set<N>(N number, int index)
        where N : IBinaryInteger<N>
        => number | (N.One << index);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Set<N>(N number, int index, bool setToOne)
        where N : IBinaryInteger<N>
    {
        // branchless
        return ((number & ~(N.One << index)) | ((setToOne ? N.One : N.Zero) << index));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Clear<N>(N number, int index)
        where N : IBinaryInteger<N>
    {
        return number & ~(N.One << index);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Toggle<N>(N number, int index)
        where N : IBinaryInteger<N>
    {
        return number ^ (N.One << index);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Read<N>(N number, int index)
        where N : IBinaryInteger<N>
    {
        return ((number >> index) & N.One) != N.Zero;
    }
}