#pragma warning disable
// ReSharper Disable All

using System.Numerics.Colors;
using System.Reflection;
using System.Reflection.Emit;
using ScrubJay.Debugging;
using ScrubJay.Expressions;
using ScrubJay.Extensions;
using ScrubJay.Imaging;
using ScrubJay.Sandboxes.ConsoleApp;
using ScrubJay.Reflection.Extensions;
using ScrubJay.Sandboxes.ConsoleApp.Utilities;
using ScrubJay.Text.Building;


var valueExtractor = new ExpressionValueExtractor<MemberInfo>(obj => obj.Is<MemberInfo>());
var extracted = valueExtractor.ExtractAll((Entity e) => e.Name);

Debugger.Break();

//console.Clear();
Console.WriteLine();
Console.WriteLine(new string('-', 47));
Console.WriteLine("Press `enter` to close this application.");
Console.WriteLine(new string('-', 47));
Console.ReadLine();