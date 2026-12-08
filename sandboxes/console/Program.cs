using ScrubJay.Debugging;
using ScrubJay.Sandboxes.ConsoleApp;
Console.OutputEncoding = Encoding.UTF8;


var ex = Testing.GetEx(-147);
var node = Dump.Value(ex).ToIndentedString();
Console.WriteLine(node);

Console.WriteLine();
Console.WriteLine("Press enter to close this program.");
Console.ReadLine();