//using System.Globalization;
//
//namespace ScrubJay.Text.Displaying.Displayable.src.Displayable;
//
///// <summary>
///// String-producing entry points. Each creates a writer from <see cref="DisplayWriterFactory"/>, renders into it, and
///// disposes it. Where a type has only its own formatting, the writer is skipped: that formatting already allocates
///// exactly the result string, so creating a writer and copying would add a second copy.
///// </summary>
//public static class DisplayText
//{
//    /// <summary>Compile-time type known.</summary>
//    public static string Of<T>(in T value)
//    {
//        IDisplayer<T> displayer = Displayer<T>.Instance;
//
//        if (displayer is ObjectPathDisplayer<T>)
//        {
//            return Of((object?)value);
//        }
//
//        using DisplayWriter writer = DisplayWriterFactory.Create();
//        displayer.DisplayTo(in value, writer);
//        return writer.ToString();
//    }
//
//    /// <summary>Only an object in hand.</summary>
//    public static string Of(object? value)
//    {
//        switch (value)
//        {
//            case null:
//                return string.Empty;
//            case string text:
//                return text;
//            case IDisplayable displayable:
//                return OfDisplayable(displayable);
//        }
//
//        if (DisplayRegistry.TryGetObjectDisplayer(value.GetType(), out IObjectDisplayer? witness))
//        {
//            using DisplayWriter writer = DisplayWriterFactory.Create();
//            witness.DisplayTo(value, writer);
//            return writer.ToString();
//        }
//
//        if (value is IFormattable formattable)
//        {
//            return formattable.ToString(null, CultureInfo.InvariantCulture);
//        }
//
//        return value.ToString() ?? string.Empty;
//    }
//
//    /// <summary>
//    /// Writes an object into an existing writer. Order: <see cref="IDisplayable"/>, registered witness by exact type,
//    /// <see cref="ISpanFormattable"/>, <see cref="IFormattable"/>, <c>ToString()</c>. A null writes nothing.
//    /// </summary>
//    public static void To(DisplayWriter writer, object? value)
//    {
//        switch (value)
//        {
//            case null:
//                return;
//            case string text:
//                writer.Append(text);
//                return;
//            case IDisplayable displayable:
//                displayable.DisplayTo(writer);
//                return;
//        }
//
//        if (DisplayRegistry.TryGetObjectDisplayer(value.GetType(), out IObjectDisplayer? witness))
//        {
//            witness.DisplayTo(value, writer);
//            return;
//        }
//
//        switch (value)
//        {
//            case ISpanFormattable spanFormattable:
//                writer.AppendSpanFormattable(spanFormattable);
//                return;
//            case IFormattable formattable:
//                writer.Append(formattable.ToString(null, CultureInfo.InvariantCulture));
//                return;
//            default:
//                writer.Append(value.ToString());
//                return;
//        }
//    }
//
//    // Generic so a struct IDisplayable is a constrained call, not a boxed interface call.
//    internal static string OfDisplayable<T>(T value)
//        where T : IDisplayable
//    {
//        using DisplayWriter writer = DisplayWriterFactory.Create();
//        value.DisplayTo(writer);
//        return writer.ToString();
//    }
//}
