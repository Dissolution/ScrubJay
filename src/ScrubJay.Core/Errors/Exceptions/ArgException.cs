#pragma warning disable CA1032

using ScrubJay.Errors.Arguments;
using ScrubJay.Errors.Utilities;
using ScrubJay.Text;

namespace ScrubJay.Errors.Exceptions;

/// <summary>
/// An enhanced <see cref="ArgumentOutOfRangeException"/>.
/// </summary>
[PublicAPI]
public sealed class ArgException :
    ArgumentOutOfRangeException
// ArgumentException, SystemException, Exception
{
    public Argument? Argument { get; }

    /// <summary>
    /// Gets the unaltered error message for this Exception.
    /// </summary>
    public override string Message => ExceptionAccess.RefMessage(this) ?? string.Empty;

    public ArgException(
        Argument? argument,
        string? message = null,
        Exception? innerException = null)
        : base()
    {
        this.Argument = argument;
        ExceptionAccess.RefActualValue(this) = argument?.Value;
        ExceptionAccess.RefParamName(this) = argument?.Name;
        ExceptionAccess.RefMessage(this) = message;
        ExceptionAccess.RefInnerException(this) = innerException;
    }

    public override string ToString()
    {
        return $"""
            {GetType().Alias} - {Argument}
                {Message}
            """;
    }
}