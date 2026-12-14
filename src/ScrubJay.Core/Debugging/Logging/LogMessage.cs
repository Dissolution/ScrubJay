using ScrubJay.Errors.Arguments;

namespace ScrubJay.Debugging.Logging;

[PublicAPI]
public sealed class LogMessage
{
    public static implicit operator LogMessage(
        [HandlesResourceDisposal] LogMessageBuilder interpolatedMessage) => new(interpolatedMessage);

    public required CompositeFormat Template { get; init; }

    public required List<Argument> Arguments { get; init; }

    public LogMessage()
    {
    }

    [SetsRequiredMembers]
    public LogMessage(string? message)
    {
        Template = CompositeFormat.Parse(message ?? "");
        Arguments = [];
    }

    [SetsRequiredMembers]
    public LogMessage([HandlesResourceDisposal] LogMessageBuilder interpolatedMessage)
    {
        // deconstruction handles disposal
        (Template, Arguments) = interpolatedMessage;
    }

    public override string ToString()
    {
        object?[] argObjects = Arguments.Select(static arg => arg.Value).ToArray();
        return string.Format(null, Template, argObjects);
    }
}