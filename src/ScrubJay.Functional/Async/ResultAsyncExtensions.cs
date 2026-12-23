namespace ScrubJay.Functional.Async;

[PublicAPI]
public static class ResultAsyncExtensions
{
    /// <summary>
    /// Gets a <see cref="ResultAwaiter{T}"/> that allows for early-return in <see langword="async"/> methods when a
    /// <see cref="Result{T,E}"/> is an Error.
    /// </summary>
    /// <param name="result"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    [MethodImpl]
    public static ResultAwaiter<T> GetAwaiter<T>(this Result<T, Exception> result) => new(result);
}