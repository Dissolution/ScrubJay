using System.Reflection;
using System.Reflection.Emit;

namespace ScrubJay.Reflection.Extensions;

[PublicAPI]
public static class EmissionExtensions
{
    extension(Label label)
    {
        public bool IsShortForm => (uint)label.GetHashCode() <= sbyte.MaxValue;
    }

    extension(LocalBuilder local)
    {
        public bool IsShortForm => local.LocalIndex <= byte.MaxValue;
    }

    extension(LocalVariableInfo local)
    {
        public bool IsShortForm => local.LocalIndex <= byte.MaxValue;
    }
}