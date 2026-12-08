using ScrubJay.Reflection.Extensions;
using ScrubJay.Text.Building;
using TextWriter = ScrubJay.Text.Building.TextWriter;

namespace ScrubJay.Text.Displaying.Displayable.Displayable;

internal static class Displayers
{
    static Displayers()
    {
    }

    private static class Registry<T>
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        private static IDisplayer<T>? _instance;
        //private static bool _hasCustomDisplayer;

        public static IDisplayer<T>? Instance
        {
            get
            {
                // do we have one?
                var instance = Volatile.Read(ref _instance);
                if (instance is not null)
                    return instance;

                // create a default one
                instance = CreateDisplayer();
                return Interlocked.CompareExchange(ref _instance, instance, null) ?? instance;
            }
        }

        private static IDisplayer<T> CreateDisplayer()
        {
            var type = typeof(T);

            if (type.IsAssignableTo<IDisplayable>())
            {
                return (IDisplayer<T>)Activator.CreateInstance(typeof(DisplayableDisplayer<>).MakeGeneric<T>())!;
            }
            else if (type.IsAssignableTo<ISpanFormattable>())
            {
                return (IDisplayer<T>)Activator.CreateInstance(typeof(SpanFormattableDisplayer<>).MakeGeneric<T>())!;
            }

            throw Ex.NotImplemented();
        }
    }


    internal sealed class DisplayableDisplayer<T> : IDisplayer<T>
        where T : IDisplayable
    {
        public void DisplayTo(in T value, TextWriter textBuilder)
        {
            value.DisplayTo(textBuilder);
        }
    }
}