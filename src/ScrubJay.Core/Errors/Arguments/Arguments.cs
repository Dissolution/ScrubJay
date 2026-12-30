namespace ScrubJay.Errors.Arguments;

[PublicAPI]
public sealed class Arguments : IReadOnlyCollection<Argument>
{
    private readonly List<Argument> _arguments = [];

    public int Count => _arguments.Count;

    public Arguments()
    {
    }

    public Arguments(params ReadOnlySpan<Argument> arguments)
    {
        _arguments = new(capacity: arguments.Length);
        _arguments.AddRange(arguments);
    }

    public Arguments(Argument[]? arguments)
    {
        if (arguments is not null)
        {
            _arguments = new(arguments);
        }
        else
        {
            _arguments = [];
        }
    }

    [OverloadResolutionPriority(100)]
    public void Add<T>(Argument<T> argument)
    {
        _arguments.Add(argument);
    }

    [OverloadResolutionPriority(90)]
    public void Add(Argument argument)
    {
        _arguments.Add(argument);
    }

    [OverloadResolutionPriority(80)]
    public void Add<T>(T? argument, [CallerArgumentExpression(nameof(argument))] string? argumentName = null)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        _arguments.Add(Argument.Capture<T>(argument, argumentName));
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerator<Argument> GetEnumerator() => _arguments.GetEnumerator();
}