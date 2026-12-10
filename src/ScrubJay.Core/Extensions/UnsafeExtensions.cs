#pragma warning disable IDE0060, CS8500, CA1720

using static InlineIL.IL;

namespace ScrubJay.Extensions;

[PublicAPI]
public static unsafe class UnsafeExtensions
{
    extension(Unsafe)
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void CopyBlock<T>(T* destination, T* source, uint itemCount)
            where T : unmanaged
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        {
            Emit.Ldarg_0();
            Emit.Ldarg_1();
            Emit.Ldarg_2();
            Emit.Sizeof<T>();
            Emit.Mul();
            Emit.Cpblk();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void CopyBlock(byte* destination, byte* source, uint byteCount)
        {
            Emit.Ldarg_0();
            Emit.Ldarg_1();
            Emit.Ldarg_2();
            Emit.Cpblk();
        }

        // void*, T*, in T, ref T
        
        public static T* VoidPtrAsPtr<T>(void* pointer)
        {
            Emit.Ldarg(nameof(pointer));
            return ReturnPointer<T>();
        }

        public static ref T VoidPtrAsRef<T>(void* pointer)
        {
            Emit.Ldarg(nameof(pointer));
            return ref ReturnRef<T>();
        }
        
        public static void* PtrAsVoidPtr<T>(T* pointer)
        {
            Emit.Ldarg(nameof(pointer));
            return ReturnPointer();
        }
        
        public static ref T PtrAsRef<T>(T* pointer)
        {
            Emit.Ldarg(nameof(pointer));
            return ref ReturnRef<T>();
        }
        
        public static void* InAsVoidPtr<T>(in T value)
        {
            Emit.Ldarg(nameof(value));
            return ReturnPointer();
        }

        public static T* InAsPtr<T>(in T value)
        {
            Emit.Ldarg(nameof(value));
            return ReturnPointer<T>();
        }

        public static ref T InAsRef<T>(in T value)
        {
            Emit.Ldarg(nameof(value));
            return ref ReturnRef<T>();
        }

        public static void* RefAsVoidPtr<T>(ref T value)
        {
            Emit.Ldarg(nameof(value));
            return ReturnPointer();
        }
        
        public static T* RefAsPtr<T>(ref T value)
        {
            Emit.Ldarg(nameof(value));
            return ReturnPointer<T>();
        }

#if !NET10_0_OR_GREATER
    extension(Unsafe)
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void* AsPointer<T>(ref readonly T value)
#if NET9_0_OR_GREATER
            where T : allows ref struct
#endif
        {
            Emit.Ldarg(nameof(value));
            Emit.Conv_U();
            return ReturnPointer();
        }
    }
#endif
    }
}