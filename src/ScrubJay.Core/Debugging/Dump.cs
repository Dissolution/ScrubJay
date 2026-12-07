namespace ScrubJay.Debugging;

public static class Dump
{
    private sealed class Dumper
    {
        // keep track of already dumped objects so we don't infinitely cycle.
        private readonly HashSet<object> _dumped = new();
    }
}