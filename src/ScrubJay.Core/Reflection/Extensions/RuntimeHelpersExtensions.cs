using System.Reflection;
using ScrubJay.Collections;

namespace ScrubJay.Reflection.Extensions;

[PublicAPI]
public static class RuntimeHelpersExtensions
{
    private static readonly MethodInfo _isRefOrContainsRefMethod =
        typeof(RuntimeHelpers)
            .GetMethod(nameof(RuntimeHelpers.IsReferenceOrContainsReferences), BindingFlags.Public | BindingFlags.Static)
            .ThrowIfNull();

    private static readonly ConcurrentTypeDictionary<bool> _isRefOrContainsRef = [];
    
    extension(RuntimeHelpers)
    {
        public static bool IsReferenceOrContainsReferences(Type type)
        {
            if (!type.IsValueType)
                return true;
            return _isRefOrContainsRef.GetOrAdd(type, IsRefOrContainsRef);
        }

        private static bool IsRefOrContainsRef(Type type)
        {
            return (bool)_isRefOrContainsRefMethod
                .MakeGenericMethod(type)
                .Invoke(null, null)
                .ThrowIfNull();
        }
    }
}