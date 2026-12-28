#pragma warning disable
// ReSharper Disable All

using System.Reflection.Emit;
using ScrubJay.Debugging;
using ScrubJay.Sandboxes.ConsoleApp;
using ScrubJay.Reflection.Extensions;
using ScrubJay.Sandboxes.ConsoleApp.Utilities;
using ScrubJay.Text.Building;

using var console = FastConsole.TryCreate().OkOrThrow();
console.Initialize();
console.Clear();

console.ForEach((ref cell) =>
{
    cell.UnicodeChar = Random.Shared.Next(0, 2) == 0 ? '\\' : '/';
    cell.Colors.ForegroundColor = CharInfoColor.BrightGreen;
});

console.DrawBuffer();

Debugger.Break();

//console.Clear();
Console.WriteLine();
Console.WriteLine(new string('-', 47));
Console.WriteLine("Press `enter` to close this application.");
Console.WriteLine(new string('-', 47));
Console.ReadLine();