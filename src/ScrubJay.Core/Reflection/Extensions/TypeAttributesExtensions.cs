using System.Reflection;

namespace ScrubJay.Reflection.Extensions;

[PublicAPI]
public static class TypeAttributesExtensions
{
    extension(TypeAttributes)
    {
        public static TypeAttributes Static
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TypeAttributes.Abstract | TypeAttributes.Sealed;
        }
    }
}