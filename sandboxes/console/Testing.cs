namespace ScrubJay.Sandboxes.ConsoleApp;

internal static class Testing
{
    public static Exception GetEx(int i)
    {
        try
        {
            ArgumentOutOfRangeException.ThrowIfNegative(i);
        }
        catch (Exception ex)
        {
            return ex;
        }

        return null!;
    }
}