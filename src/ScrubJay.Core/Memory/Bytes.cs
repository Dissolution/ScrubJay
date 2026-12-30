#pragma warning disable IDE0060

using System.Buffers;
using System.Text.Unicode;
using static InlineIL.IL;
using InlineIL;

namespace ScrubJay.Memory;

[PublicAPI]
public static unsafe class Bytes
{
#region Initblk + Cpblk

    public static void InitBlock(scoped ref byte address, byte value, uint count)
    {
        Emit.Ldarg(nameof(address));
        Emit.Ldarg(nameof(value));
        Emit.Ldarg(nameof(count));
        Emit.Initblk();
    }

    public static void InitBlockUnaligned(scoped ref byte address, byte value, uint count)
    {
        Emit.Ldarg(nameof(address));
        Emit.Ldarg(nameof(value));
        Emit.Ldarg(nameof(count));
        Emit.Unaligned(1);
        Emit.Initblk();
    }

    public static void CopyBlock(scoped ref byte destination, scoped ref readonly byte source, uint byteCount)
    {
        Emit.Ldarg(nameof(destination));
        Emit.Ldarg(nameof(source));
        Emit.Ldarg(nameof(byteCount));
        Emit.Cpblk();
    }

    public static void CopyBlockUnaligned(scoped ref byte destination, scoped ref readonly byte source, uint byteCount)
    {
        Emit.Ldarg(nameof(destination));
        Emit.Ldarg(nameof(source));
        Emit.Ldarg(nameof(byteCount));
        Emit.Unaligned(1);
        Emit.Cpblk();
    }

#endregion

#region unmanaged

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<byte> AsBytes<T>(ref T value)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
        where T : unmanaged
#endif
    {
        Emit.Ldarg(nameof(value));
        Emit.Sizeof<T>();
        Emit.Newobj(MethodRef.Constructor(typeof(Span<byte>), [typeof(void*), typeof(int)]));
#if NET9_0_OR_GREATER
        return Return<Span<byte>>();
#else
        Emit.Ret();
        throw Unreachable();
#endif
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<byte> AsReadOnlyBytes<T>(ref readonly T value)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
        where T : unmanaged
#endif
    {
        Emit.Ldarg(nameof(value));
        Emit.Sizeof<T>();
        Emit.Newobj(MethodRef.Constructor(typeof(ReadOnlySpan<byte>), [typeof(void*), typeof(int)]));
#if NET9_0_OR_GREATER
        return Return<ReadOnlySpan<byte>>();
#else
        Emit.Ret();
        throw Unreachable();
#endif
    }

    public static byte[] GetBytes<T>(ref readonly T value)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
        where T : unmanaged
#endif
    {
        byte[] bytes = new byte[Unsafe.SizeOf<T>()];
        Unsafe.WriteUnaligned<T>(ref MemoryMarshal.GetReference<byte>((Span<byte>)bytes), value);
        return bytes;
    }


    public static void Initialize<T>(scoped ref T value)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
    where T : unmanaged
#endif
    {
        Emit.Ldarg(nameof(value));
        Emit.Ldc_I4_0();
        Emit.Sizeof<T>();
        Emit.Unaligned(1);
        Emit.Initblk();
    }

    public static T Clone<T>(ref readonly T value)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
        where T : unmanaged
#endif
    {
        Emit.Ldarg(nameof(value));
        Emit.Unaligned(1);
        Emit.Ldobj<T>();
        return Return<T>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CloneInto<T>(scoped ReadOnlySpan<T> source, scoped Span<T> destination)
        where T : unmanaged
    {
        var sourceBytes = MemoryMarshal.AsBytes(source);
        var destinationBytes = MemoryMarshal.AsBytes(destination);
        sourceBytes.CopyTo(destinationBytes);
    }


    public static TOut Reinterpret<TIn, TOut>(ref readonly TIn input)
#if NET9_0_OR_GREATER
        where TIn : unmanaged, allows ref struct
        where TOut : unmanaged, allows ref struct
#else
        where TIn : unmanaged
        where TOut : unmanaged
#endif
    {
        if (Unsafe.SizeOf<TIn>() != Unsafe.SizeOf<TOut>())
            throw Ex.Arg(input, $"The generic types must have the same size: sizeof({typeof(TIn).Alias}) ({Unsafe.SizeOf<TIn>()}) != sizeof({typeof(TOut).Alias}) ({Unsafe.SizeOf<TOut>()})");
        return Unsafe.BitCast<TIn, TOut>(input);
    }

    public static ref TOut ReinterpretRef<TIn, TOut>(ref TIn input)
#if NET9_0_OR_GREATER
        where TIn : unmanaged, allows ref struct
        where TOut : unmanaged, allows ref struct
#else
        where TIn : unmanaged
        where TOut : unmanaged
#endif
    {
        if (Unsafe.SizeOf<TIn>() != Unsafe.SizeOf<TOut>())
            throw Ex.Arg(input, $"The generic types must have the same size: sizeof({typeof(TIn).Alias}) ({Unsafe.SizeOf<TIn>()}) != sizeof({typeof(TOut).Alias}) ({Unsafe.SizeOf<TOut>()})");
        return ref Unsafe.As<TIn, TOut>(ref input);
    }

#endregion

#region Reading

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryRead<T>(ReadOnlySpan<byte> source, out T value)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
        where T : unmanaged
#endif
    {
        if (source.Length < sizeof(T))
        {
            value = default;
            return false;
        }

        value = Unsafe.ReadUnaligned<T>(ref MemoryMarshal.GetReference(source));
        return true;
    }

    public static bool TryRead<T>(ReadOnlySpan<byte> source, out T value, Endianness endianness)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
        where T : unmanaged
#endif
    {
        if (source.Length < sizeof(T))
        {
            value = default;
            return false;
        }

        value = Unsafe.ReadUnaligned<T>(ref MemoryMarshal.GetReference(source));
        if (endianness.IsNonSystem)
        {
            Reverse(ref value);
        }

        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ArsOption<T> TryRead<T>(ReadOnlySpan<byte> source)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
        where T : unmanaged
#endif
    {
        if (source.Length < sizeof(T))
        {
            return default;
        }

        return Unsafe.ReadUnaligned<T>(ref MemoryMarshal.GetReference(source));
    }

    public static ArsOption<T> TryRead<T>(ReadOnlySpan<byte> source, Endianness endianness)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
        where T : unmanaged
#endif
    {
        if (source.Length < sizeof(T))
        {
            return default;
        }

        var value = Unsafe.ReadUnaligned<T>(ref MemoryMarshal.GetReference(source));
        if (endianness.IsNonSystem)
        {
            Reverse(ref value);
        }
        return value;
    }

#endregion /Reading

#region Writing

    public static bool TryWrite<T>(Span<byte> destination, ref readonly T value, out int bytesWritten)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
        where T : unmanaged
#endif
    {
        if (destination.Length < sizeof(T))
        {
            bytesWritten = 0;
            return false;
        }

        Unsafe.WriteUnaligned(ref MemoryMarshal.GetReference(destination), value);
        bytesWritten = sizeof(T);
        return true;
    }

    public static bool TryWrite<T>(Span<byte> destination, ref readonly T value, out int bytesWritten, Endianness endianness)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
        where T : unmanaged
#endif
    {
        if (destination.Length < sizeof(T))
        {
            bytesWritten = 0;
            return false;
        }

        Unsafe.WriteUnaligned(ref MemoryMarshal.GetReference(destination), value);

        if (endianness.IsNonSystem)
        {
            Reverse(destination.Slice(0, sizeof(T)));
        }

        bytesWritten = sizeof(T);
        return true;
    }

    public static Option<int> TryWrite<T>(Span<byte> destination, ref readonly T value)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
        where T : unmanaged
#endif
    {
        if (destination.Length < sizeof(T))
        {
            return default;
        }

        Unsafe.WriteUnaligned(ref MemoryMarshal.GetReference(destination), value);
        return sizeof(T);
    }

#endregion /Writing


    public static string ToString(scoped ReadOnlySpan<byte> bytes, Encoding? encoding = null)
    {
        return (encoding ?? Encoding.UTF8).GetString(bytes);
    }

    public static Option<string> TryToString(scoped ReadOnlySpan<byte> bytes)
    {
        int count = Encoding.UTF8.GetMaxCharCount(bytes.Length);
        Span<char> dest = count <= 512 ? stackalloc char[count] : new char[count];

        var status = Utf8.ToUtf16(bytes, dest, out int bytesRead, out int charsWritten, false, true);
        if (status == OperationStatus.Done && bytesRead == bytes.Length)
        {
            string str = dest.Slice(0, charsWritten).AsString();
            return str;
        }

        Debugger.Break();
        return default;
    }


#region Reverse

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Reverse<T>(Span<T> span)
    {
        MemoryExtensions.Reverse<T>(span);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Reverse<T>(T[]? array)
    {
        if (array is not null)
        {
            Array.Reverse<T>(array);
        }
    }

    public static void Reverse<T>(ref T value)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
        where T : unmanaged
#endif
    {
        Span<byte> bytes = AsBytes(ref value);
        MemoryExtensions.Reverse<byte>(bytes);
    }

#endregion

#region Reversed

    /// <summary>
    /// Reverses a primitive value by performing an endianness swap of the specified <see cref="byte" /> value, which effectively does nothing for an <see cref="byte" />.
    /// </summary>
    /// <param name="u8">The value to reverse.</param>
    /// <returns>The passed-in value, unmodified.</returns>
    /// <remarks>This method effectively does nothing and was added only for consistency.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static byte Reversed(byte u8) => u8;

    /// <summary>
    /// Reverses a primitive value by performing an endianness swap of the specified <see cref="sbyte" /> value, which effectively does nothing for an <see cref="sbyte" />.
    /// </summary>
    /// <param name="i8">The value to reverse.</param>
    /// <returns>The passed-in value, unmodified.</returns>
    /// <remarks>This method effectively does nothing and was added only for consistency.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static sbyte Reversed(sbyte i8) => i8;

    /// <summary>
    /// Reverses a primitive value by performing an endianness swap of the specified <see cref="ushort" /> value.
    /// </summary>
    /// <param name="u16">The value to reverse.</param>
    /// <returns>The reversed value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ushort Reversed(ushort u16)
    {
        return (ushort)((u16 >> 8) + (u16 << 8));
    }

    /// <summary>
    /// Reverses a primitive value by performing an endianness swap of the specified <see cref="short" /> value.
    /// </summary>
    /// <param name="i16">The value to reverse.</param>
    /// <returns>The reversed value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static short Reversed(short i16) => (short)Reversed((ushort)i16);

    /// <summary>
    /// Reverses a primitive value by performing an endianness swap of the specified <see cref="char" /> value.
    /// </summary>
    /// <param name="ch">The value to reverse.</param>
    /// <returns>The reversed value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static char Reversed(char ch) => (char)Reversed((ushort)ch);

    /// <summary>
    /// Reverses a primitive value by performing an endianness swap of the specified <see cref="uint" /> value.
    /// </summary>
    /// <param name="u32">The value to reverse.</param>
    /// <returns>The reversed value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint Reversed(uint u32)
    {
        return BitOperations.RotateRight(u32 & 0x00FF00FFu, 8)
            + BitOperations.RotateLeft(u32 & 0xFF00FF00u, 8);
    }

    /// <summary>
    /// Reverses a primitive value by performing an endianness swap of the specified <see cref="int" /> value.
    /// </summary>
    /// <param name="i32">The value to reverse.</param>
    /// <returns>The reversed value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Reversed(int i32) => (int)Reversed((uint)i32);

    /// <summary>
    /// Reverses a primitive value by performing an endianness swap of the specified <see cref="ulong" /> value.
    /// </summary>
    /// <param name="u64">The value to reverse.</param>
    /// <returns>The reversed value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong Reversed(ulong u64)
    {
        return ((ulong)Reversed((uint)u64) << 32)
            + Reversed((uint)(u64 >> 32));
    }

    /// <summary>
    /// Reverses a primitive value by performing an endianness swap of the specified <see cref="long" /> value.
    /// </summary>
    /// <param name="i64">The value to reverse.</param>
    /// <returns>The reversed value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long Reversed(long i64) => (long)Reversed((ulong)i64);

    /// <summary>
    /// Reverses a primitive value by performing an endianness swap of the specified <see cref="UInt128" /> value.
    /// </summary>
    /// <param name="u128">The value to reverse.</param>
    /// <returns>The reversed value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static UInt128 Reversed(UInt128 u128)
    {
        return new UInt128(
            Reversed(u128.Lower),
            Reversed(u128.Upper)
        );
    }

    /// <summary>
    /// Reverses a primitive value by performing an endianness swap of the specified <see cref="Int128" /> value.
    /// </summary>
    /// <param name="i128">The value to reverse.</param>
    /// <returns>The reversed value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Int128 Reversed(Int128 i128)
    {
        return new Int128(
            Reversed(i128.Lower),
            Reversed(i128.Upper)
        );
    }


    /// <summary>
    /// Reverses a primitive value by performing an endianness swap of the specified <see cref="nuint" /> value.
    /// </summary>
    /// <param name="uNative">The value to reverse.</param>
    /// <returns>The reversed value.</returns>
    public static nuint Reversed(nuint uNative)
    {
        {
            if (nuint.Size == sizeof(UInt128))
                return (nuint)Reversed((UInt128)uNative);
            if (nuint.Size == sizeof(ulong))
                return (nuint)Reversed((ulong)uNative);
            if (nuint.Size == sizeof(uint))
                return (nuint)Reversed((uint)uNative);
            if (nuint.Size == sizeof(ushort))
                return (nuint)Reversed((ushort)uNative);
            if (nuint.Size == sizeof(byte))
                return (nuint)Reversed((byte)uNative);
            throw Ex.NotImplemented();
        }
    }

    /// <summary>
    /// Reverses a primitive value by performing an endianness swap of the specified <see cref="nint" /> value.
    /// </summary>
    /// <param name="iNative">The value to reverse.</param>
    /// <returns>The reversed value.</returns>
    public static nint Reversed(nint iNative)
    {
        if (nint.Size == sizeof(Int128))
            return (nint)Reversed((Int128)iNative);
        if (nint.Size == sizeof(long))
            return (nint)Reversed((long)iNative);
        if (nint.Size == sizeof(int))
            return (nint)Reversed((int)iNative);
        if (nint.Size == sizeof(short))
            return (nint)Reversed((short)iNative);
        if (nint.Size == sizeof(sbyte))
            return (nint)Reversed((sbyte)iNative);
        throw Ex.NotImplemented();
    }

    public static T Reversed<T>(ref readonly T value)
#if NET9_0_OR_GREATER
        where T : unmanaged, allows ref struct
#else
        where T : unmanaged
#endif
    {
        byte[] buffer = GetBytes(in value);
        MemoryExtensions.Reverse(buffer);
        return Unsafe.ReadUnaligned<T>(ref MemoryMarshal.GetReference(buffer));
    }

#endregion
}