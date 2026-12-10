namespace ScrubJay.Utilities;

[PublicAPI]
public static class Disposable
{
    public static IDisposable Invoke(Action? action) => new ActionDisposable(action);
    public static IAsyncDisposable InvokeAsync(Func<ValueTask>? asyncAction) => new ActionAsyncDisposable(asyncAction);
}

[PublicAPI]
internal sealed class ActionDisposable : IDisposable
{
    private Action? _onDispose;

    public ActionDisposable(Action? onDispose)
    {
        _onDispose = onDispose;
    }

    ~ActionDisposable()
    {
        this.Dispose();
    }

    public void Dispose()
    {
        var onDispose = Interlocked.Exchange(ref _onDispose, null);

        try
        {
            onDispose?.Invoke();
        }
        catch
        {
            // swallow everything
        }

        GC.SuppressFinalize(this);
    }
}

[PublicAPI]
internal sealed class ActionAsyncDisposable : IAsyncDisposable
{
    private Func<ValueTask>? _onDispose;

    public ActionAsyncDisposable(Func<ValueTask>? onDispose)
    {
        _onDispose = onDispose;
    }

    public async ValueTask DisposeAsync()
    {
        var onDispose = Interlocked.Exchange(ref _onDispose, null);
        if (onDispose is null)
            return;

        try
        {
            await onDispose();
        }
        catch
        {
            // swallow everything
        }
    }
}