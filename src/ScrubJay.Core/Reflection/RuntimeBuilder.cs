using System.Reflection;
using System.Reflection.Emit;

namespace ScrubJay.Reflection;

[PublicAPI]
public static class RuntimeBuilder
{
    public static AssemblyName AssemblyName { get; } = new("ScrubJay.Reflection.Runtime");

#if NETFRAMEWORK
    public static AssemblyBuilder Assembly { get; } = AppDomain.CurrentDomain.DefineDynamicAssembly(AssemblyName, AssemblyBuilderAccess.Run);
#else
    public static AssemblyBuilder Assembly { get; } = AssemblyBuilder.DefineDynamicAssembly(AssemblyName, AssemblyBuilderAccess.Run);
#endif

    public static ModuleBuilder Module { get; } = Assembly.DefineDynamicModule(AssemblyName.FullName);
}