namespace ScrubJay.Sandboxes.ConsoleApp;

public record class Entity
{
    public int Id { get; set; }
    public string? Name { get; set; }
}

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