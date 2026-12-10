using System.Reflection;

namespace ScrubJay.Reflection.Extensions;

[PublicAPI]
public static class MethodBaseExtensions
{
    extension(MethodBase? method)
    {
        public int ParameterCount
        {
            get
            {
                if (method is null)
                    return 0;
                return method.GetParameters().Length;
            }
        }

        public Type[] GetParameterTypes()
        {
            if (method is null)
                return [];

            return Array.ConvertAll(method.GetParameters(), static parameter => parameter.ParameterType);
        }
    }
}