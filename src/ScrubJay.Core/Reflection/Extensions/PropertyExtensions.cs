using System.Reflection;

namespace ScrubJay.Reflection.Extensions;

[PublicAPI]
public static class PropertyExtensions
{
    extension(PropertyInfo property)
    {
        public bool IsIndexer => property.GetIndexParameters().Length > 0;
    }
}