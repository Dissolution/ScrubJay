using System.Collections.Concurrent;

namespace ScrubJay.Collections.Pooling;

[PublicAPI]
public sealed class BoundedConcurrentNest<I> : Nest<I>
    where I : class
{
    private I? _fastInstance;
    private readonly ConcurrentQueue<I> _pooledInstances;

    private readonly int _maximumCount;
    private int _count;

    private readonly Func<I> _createInstance;
    private readonly Action<I>? _cleanInstance;
    private readonly Action<I>? _disposeInstance;

    public BoundedConcurrentNest(
        int maxRetained,
        Func<I> createInstance,
        Action<I>? cleanInstance = null,
        Action<I>? disposeInstance = null)
    {
        _fastInstance = default;
        _pooledInstances = [];
        _maximumCount = int.Clamp(maxRetained, 0, 1_000_000_000);
        _count = 0;
        _createInstance = createInstance ?? Activator.CreateInstance<I>;
        _cleanInstance = cleanInstance;
        _disposeInstance = disposeInstance;
    }

    public override I Rent()
    {
        I? instance = _fastInstance;
        if (instance is not null && Interlocked.CompareExchange<I?>(ref _fastInstance, null, instance) == instance)
        {
            int count = Interlocked.Decrement(ref _count);
            Debug.Assert(count >= 0);
            return instance;
        }

        if (_pooledInstances.TryDequeue(out instance))
        {
            int count = Interlocked.Decrement(ref _count);
            Debug.Assert(count >= 0);
            return instance;
        }

        return _createInstance();
    }

    public override void Return(I? instance)
    {
        if (instance is null)
            return;

        // always clean the instance
        _cleanInstance?.Invoke(instance);

        // try to reserve a slot for this instance
        if (Interlocked.Increment(ref _count) <= _maximumCount)
        {
            // we have a slot

            // try to store in fast instance
            if (_fastInstance is not null || Interlocked.CompareExchange(ref _fastInstance, instance, null) != null)
            {
                // have to store in pool
                _pooledInstances.Enqueue(instance);
            }
        }
        else
        {
            // rollback the increment - we did not get a slot
            int count = Interlocked.Decrement(ref _count);
            Debug.Assert(count >= 0);

            // drop this instance
            _disposeInstance?.Invoke(instance);
        }
    }
}