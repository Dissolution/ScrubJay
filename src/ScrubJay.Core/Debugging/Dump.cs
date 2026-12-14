//using System.Collections.Frozen;
//using System.Reflection;
//using ScrubJay.Collections;
//using ScrubJay.Errors.Arguments;
//using ScrubJay.Reflection.Extensions;
//using ScrubJay.Text.Building;
//
//namespace ScrubJay.Debugging;
//
//public static class DumpNodeExtensions
//{
//    private static void Display(IndentedTextBuilder builder, object? obj)
//    {
//        if (obj is null)
//        {
//            builder.Write("null");
//        }
//        else if (obj is bool boolean)
//        {
//            builder.Write(boolean ? "true" : "false");
//        }
//        else if (obj is byte u8)
//        {
//            builder.Format(u8, "D");
//        }
//        else if (obj is sbyte i8)
//        {
//            builder.Format(i8, "D");
//        }
//        else if (obj is short i16)
//        {
//            builder.Format(i16, "D");
//        }
//        else if (obj is ushort u16)
//        {
//            builder.Format(u16, "D");
//        }
//        else if (obj is int i32)
//        {
//            builder.Format(i32, "D");
//        }
//        else if (obj is uint u32)
//        {
//            builder.Format(u32, "D").Write('U');
//        }
//        else if (obj is long i64)
//        {
//            builder.Format(i64, "D").Write('L');
//        }
//        else if (obj is ulong u64)
//        {
//            builder.Format(u64, "D").Write("UL");
//        }
//        else if (obj is nint nativeInt)
//        {
//            builder.Format(nativeInt, "D");
//        }
//        else if (obj is nuint nativeUInt)
//        {
//            builder.Format(nativeUInt, "D");
//        }
//        else if (obj is BigInteger bigInt)
//        {
//            builder.Format(bigInt, "R");
//        }
//#if NET6_0_OR_GREATER
//        else if (obj is Half f16)
//        {
//            builder.Format(f16, "R");
//        }
//#endif
//        else if (obj is float f32)
//        {
//            builder.Format(f32, "G9").Write('f');
//        }
//        else if (obj is double f64)
//        {
//            builder.Format(f64, "G17").Write('d');
//        }
//        else if (obj is decimal dec)
//        {
//            // default is round-trippable
//            builder.Format(dec).Write('m');
//        }
//        else if (obj is TimeSpan timeSpan)
//        {
//            builder.Format(timeSpan, "c");
//        }
//#if NET6_0_OR_GREATER
//        else if (obj is TimeOnly time)
//        {
//            builder.Format(time, "O");
//        }
//        else if (obj is DateOnly date)
//        {
//            builder.Format(date, "O");
//        }
//#endif
//        else if (obj is DateTime dateTime)
//        {
//            builder.Format(dateTime, "O");
//        }
//        else if (obj is DateTimeOffset dateTimeOffset)
//        {
//            builder.Format(dateTimeOffset, "O");
//        }
//        else if (obj is Guid guid)
//        {
//            builder.Format(guid, "D");
//        }
//        else if (obj is char ch)
//        {
//            builder.Write("'");
//            builder.Write(ch);
//            builder.Write("'");
//        }
//        else if (obj is string str)
//        {
//            builder.Write('"');
//            builder.Write(str);
//            builder.Write('"');
//        }
//#if !NETSTANDARD2_0
//        else if (obj is ITuple tuple)
//        {
//            builder.Append('(')
//                .Delimit(", ", tuple.AsEnumerable(), static (b, o) => Display(b, o))
//                .Append(')');
//        }
//#endif
//        else if (obj is Array array)
//        {
//            DisplayArray(builder, array);
//        }
//        else if (obj is Type type)
//        {
//            builder.Write(type.Alias);
//        }
//        else
//        {
//            // simple tostring
//            builder.Write(obj);
//        }
//    }
//
//    private static void DisplayArray(IndentedTextBuilder builder, Array array)
//    {
//        Debug.Assert(array is not null);
//        int rank = array!.Rank;
//        if (rank == 1)
//        {
//            var lb = array.GetLowerBound(0);
//            var ub = array.GetUpperBound(0);
//            if (ub < 0)
//            {
//                builder.Write("[]");
//            }
//            else
//            {
//                builder
//                    .Append('[')
//                    .Delimit(", ", (IEnumerable<object?>)array, static (b, o) => Display(b, o))
//                    .Append(']');
//            }
//        }
//        else
//        {
//            throw new NotImplementedException();
//        }
//    }
//
//
//    private static void Write(IndentedTextBuilder builder, DumpNode node)
//    {
//        var argument = node.Argument;
//        builder.Append(argument.Name)
//            .Append(": ")
//            .Append(argument.Type.Alias)
//            .Append(" = ");
//
//        if (node.Children.IsDefaultOrEmpty)
//        {
//            Display(builder, argument.Value);
//        }
//        else
//        {
//            builder
//                .Indent()
//                .Enumerate(node.Children, static (b, c) =>
//                {
//                    b.NewLine();
//                    Write(b, c);
//                })
//                .Dedent();
//        }
//    }
//
//    public static string ToIndentedString(this DumpNode dumpNode)
//    {
//        using var builder = IndentedTextBuilder.New;
//        Write(builder, dumpNode);
//        return builder.ToString();
//    }
//}
//
//[PublicAPI]
//public static class Dump
//{
//    public static DumpNode Value<T>(T? value, [CallerArgumentExpression(nameof(value))] string? valueName = null)
//    {
//        var dumper = new Dumper();
//        return dumper.Dump(Argument.Capture(value, valueName));
//    }
//
//    private sealed class Dumper
//    {
//        private static readonly FrozenSet<Type> _skipTypes =
//        [
//            typeof(string),
//            typeof(Type),
//            typeof(object),
//        ];
//        
//        private static readonly FrozenSet<Type> _skipAssignableTypes =
//        [
//            typeof(ITuple),
//            typeof(MemberInfo),
//        ];
//
//        // keep track of already dumped objects so we don't infinitely cycle.
//        private readonly HashSet<object> _dumped = new();
//
//
//        public DumpNode Dump(Argument argument, DumpNode? parentNode = null)
//        {
//            var (name, type, value) = argument;
//
//            var node = new DumpNode()
//            {
//                Parent = parentNode,
//                Argument = argument,
//            };
//
//            if (type is null
//                || value is null
//                || !RuntimeHelpers.IsReferenceOrContainsReferences(type)
//                || _skipTypes.Contains(type)
//                || _skipAssignableTypes.Any(t => type.IsAssignableTo(t)))
//            {
//                return node;
//            }
//
//            if (value is Array array)
//            {
//                throw Ex.NotImplemented();
//            }
//
//            if (value is IEnumerable enumerable)
//            {
//                var values = View.Build<DumpNode>();
//                int i = 0;
//                foreach (var item in enumerable)
//                {
//                    values.Add(Dump(Argument.Create($"item.{i++}", item)));
//                }
//                
//                node.Children = values;
//                return node;
//            }
//
//
//            var properties = type
//                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
//                .Where(static prop => prop.CanRead)
//                .Where(static prop => !prop.IsIndexer)
//                .ToList();
//
//            var children = View.Build<DumpNode>(properties.Count);
//            foreach (var property in properties)
//            {
//                var pValue = Result
//                    .Try(() => property.GetValue(value))
//                    .IsOk(out var ok, out var error)
//                    ? ok
//                    : error;
//                var pArg = Argument.Create(property.Name, property.PropertyType, pValue);
//                var child = Dump(pArg, node);
//                children.Add(child);
//            }
//            node.Children = children;
//            return node;
//        }
//    }
//}