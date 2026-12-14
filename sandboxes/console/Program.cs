#pragma warning disable
// ReSharper Disable All

using System.Reflection.Emit;
using ScrubJay.Debugging;
using ScrubJay.Sandboxes.ConsoleApp;
using ScrubJay.Reflection.Extensions;
using ScrubJay.Text.Building;

Console.OutputEncoding = Encoding.UTF8;


var opcodes = OpCodes.All.Where(static op => op.UsesLocal()).ToList();

var txt = TextBuilder.New
    .Append('[')
    .Delimit(", ", opcodes, (b, op) =>
    {
        b.Append("OpCodes.");
        var name = op.Name!;
        b.Write(char.ToUpper(name[0]));
        b.Write(name.Replace('.', '_').AsSpan(1));
    })
    .Append(']')
    .ToStringAndDispose();


Debugger.Break();
Console.WriteLine();
Console.WriteLine("Press enter to close this program.");
Console.ReadLine();