//using System.Reflection;
//using ScrubJay.Collections;
//
//namespace ScrubJay.Text.Displaying.Displayable.src.Displayable;
//
//internal static class DisplayRegistry
//{
//    private static readonly Lock _lock = new();
//    private static readonly ConcurrentTypeDictionary<IObjectDisplayer> _objectDisplayers = [];
//    private static readonly HashSet<Assembly> _scannedAssemblies = [];
//
//    static DisplayRegistry()
//    {
//        RegisterBuiltIns();
//    }
//
//    /// <summary>
//    /// Raised when a scan triggered by an assembly load fails. The failure is reported here instead of thrown, because
//    /// the load event runs inside whatever unrelated code caused the load.
//    /// </summary>
//    public static event Action<Assembly, Exception>? ScanFailed;
//
//    /// <summary>
//    /// Two assemblies wrapping the same foreign type is a startup error unless one passes <paramref name="replace"/>.
//    /// A type that implements <see cref="IDisplayable"/> already has its renderer and cannot have a witness.
//    /// </summary>
//    public static void Register<T>(IDisplayer<T> displayer, bool replace = false)
//    {
//        ArgumentNullException.ThrowIfNull(displayer);
//
//        if (typeof(IDisplayable).IsAssignableFrom(typeof(T)))
//        {
//            throw new InvalidOperationException($"{typeof(T)} implements IDisplayable and cannot also have a registered witness.");
//        }
//
//        lock (_lock)
//        {
//            if (!replace && Displayer<T>.HasExplicitWitness)
//            {
//                throw new InvalidOperationException($"A witness for {typeof(T)} is already registered; pass replace: true to override it.");
//            }
//
//            Displayer<T>.SetExplicit(displayer);
//            _objectDisplayers[typeof(T)] = new ObjectAdapter<T>(displayer);
//        }
//    }
//
//    /// <summary>
//    /// Registers every <see cref="DisplayerBase{T}"/> subclass found in the marked assemblies and returns how many.
//    /// Assemblies and types are visited in ordinal name order so a conflict reports the same way on every run. An
//    /// assembly is scanned once; asking again returns without registering anything.
//    /// </summary>
//    [RequiresUnreferencedCode("Reads types the trimmer may have removed; use a generated registration method when trimming.")]
//    public static int Scan(IEnumerable<Assembly> assemblies, bool replace = false)
//    {
//        ArgumentNullException.ThrowIfNull(assemblies);
//        int registered = 0;
//
//        foreach (Assembly assembly in assemblies.Distinct().OrderBy(a => a.FullName, StringComparer.Ordinal))
//        {
//            if (!assembly.IsDefined(typeof(DisplayerAssemblyAttribute), inherit: false))
//            {
//                continue;
//            }
//
//            lock (_lock)
//            {
//                if (!_scannedAssemblies.Add(assembly))
//                {
//                    continue;
//                }
//            }
//
//            registered += ScanAssembly(assembly, replace);
//        }
//
//        return registered;
//    }
//
//    /// <summary>
//    /// Scans what is loaded now and every assembly loaded afterwards. Returns the count registered by the initial scan.
//    /// </summary>
//    [RequiresUnreferencedCode("Reads types the trimmer may have removed; use a generated registration method when trimming.")]
//    public static int WatchAssemblyLoads()
//    {
//        AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoad;
//
//        // An assembly that loads between the subscription and this call is scanned once either way.
//        return Scan(AppDomain.CurrentDomain.GetAssemblies());
//    }
//
//    // Exact runtime type only: a derived type of a registered type, or an unregistered closed generic, misses.
//    internal static bool TryGetObjectDisplayer(Type type, [NotNullWhen(true)] out IObjectDisplayer? displayer)
//    {
//        return _objectDisplayers.TryGetValue(type, out displayer);
//    }
//
//    [RequiresUnreferencedCode("Reads types the trimmer may have removed.")]
//    private static int ScanAssembly(Assembly assembly, bool replace)
//    {
//        Type[] types;
//
//        try
//        {
//            types = assembly.GetTypes();
//        }
//        catch (ReflectionTypeLoadException ex)
//        {
//            throw new InvalidOperationException($"Could not load every type in {assembly.GetName().Name}; fix its dependencies before scanning.", ex);
//        }
//
//        int registered = 0;
//
//        foreach (Type type in types.OrderBy(t => t.FullName, StringComparer.Ordinal))
//        {
//            if (!type.IsClass || type.IsAbstract || type.ContainsGenericParameters || !typeof(IRegistrableDisplayer).IsAssignableFrom(type))
//            {
//                continue;
//            }
//
//            ConstructorInfo? constructor = type.GetConstructor(Type.EmptyTypes);
//
//            if (constructor is null)
//            {
//                throw new InvalidOperationException($"{type} derives from DisplayerBase<T> but has no public parameterless constructor; register it by hand.");
//            }
//
//            ((IRegistrableDisplayer)constructor.Invoke(null)).Register(replace);
//            registered++;
//        }
//
//        return registered;
//    }
//
//    [RequiresUnreferencedCode("Reads types the trimmer may have removed.")]
//    private static void OnAssemblyLoad(object? sender, AssemblyLoadEventArgs args)
//    {
//        try
//        {
//            Scan([args.LoadedAssembly]);
//        }
//        catch (Exception ex)
//        {
//            ScanFailed?.Invoke(args.LoadedAssembly, ex);
//        }
//    }
//
//    // ISO 8601 for dates and times; invariant culture everywhere.
//    private static void RegisterBuiltIns()
//    {
//        Register(new SpanFormattableDisplayer<Guid>());
//        Register(new SpanFormattableDisplayer<int>());
//        Register(new SpanFormattableDisplayer<long>());
//        Register(new SpanFormattableDisplayer<double>());
//        Register(new SpanFormattableDisplayer<decimal>());
//        Register(new SpanFormattableDisplayer<DateTime>("O"));
//        Register(new SpanFormattableDisplayer<DateTimeOffset>("O"));
//        Register(new SpanFormattableDisplayer<DateOnly>("O"));
//        Register(new SpanFormattableDisplayer<TimeOnly>("O"));
//        Register(new SpanFormattableDisplayer<TimeSpan>("c"));
//    }
//}
