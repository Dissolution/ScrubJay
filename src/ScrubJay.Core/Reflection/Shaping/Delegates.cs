namespace ScrubJay.Reflection.Shaping;

#region Fields

[PublicAPI]
public delegate ref V FieldRef<I, V>(ref I instance)
#if NET9_0_OR_GREATER
    where I : allows ref struct
    where V : allows ref struct
#endif
;

[PublicAPI]
public delegate V FieldGetter<I, out V>(ref readonly I instance)
#if NET9_0_OR_GREATER
    where I : allows ref struct
    where V : allows ref struct
#endif
;

[PublicAPI]
public delegate void FieldSetter<I, in V>(ref I instance, V value)
#if NET9_0_OR_GREATER
    where I : allows ref struct
    where V : allows ref struct
#endif
;

#endregion

#region Properties

[PublicAPI]
public delegate V PropertyGetter<I, out V>(ref I instance)
#if NET9_0_OR_GREATER
    where I : allows ref struct
    where V : allows ref struct
#endif
;

[PublicAPI]
public delegate void PropertySetter<I, in V>(ref I instance, V value)
#if NET9_0_OR_GREATER
    where I : allows ref struct
    where V : allows ref struct
#endif
;

#endregion

#region Events

[PublicAPI]
public delegate void EventAdder<I, in EH>(ref I instance, EH handler)
    where EH : Delegate
#if NET9_0_OR_GREATER
    where I : allows ref struct
#endif
;

[PublicAPI]
public delegate void EventRemover<I, in EH>(ref I instance, EH handler)
    where EH : Delegate
#if NET9_0_OR_GREATER
    where I : allows ref struct
#endif
;

[PublicAPI]
public delegate void EventRaiser<I>(ref I instance, params ReadOnlySpan<object?> args)
#if NET9_0_OR_GREATER
    where I : allows ref struct
#endif
;

#endregion

#region Constructors

[PublicAPI]
public delegate I Constructor<out I>(params ReadOnlySpan<object?> args)
#if NET9_0_OR_GREATER
    where I : allows ref struct
#endif
;

[PublicAPI]
public delegate I Constructor<out I, in A1>(A1 arg1)
#if NET9_0_OR_GREATER
    where I : allows ref struct
    where A1 : allows ref struct
#endif
;

[PublicAPI]
public delegate I Constructor<out I, in A1, in A2>(A1 arg1, A2 arg2)
#if NET9_0_OR_GREATER
    where I : allows ref struct
    where A1 : allows ref struct
    where A2 : allows ref struct
#endif
;

[PublicAPI]
public delegate I Constructor<out I, in A1, in A2, in A3>(A1 arg1, A2 arg2, A3 arg3)
#if NET9_0_OR_GREATER
    where I : allows ref struct
    where A1 : allows ref struct
    where A2 : allows ref struct
    where A3 : allows ref struct
#endif
;

#endregion

#region Methods

[PublicAPI]
public delegate R MethodInvoker<I, out R>(ref I instance, params ReadOnlySpan<object?> args)
#if NET9_0_OR_GREATER
    where I : allows ref struct
    where R : allows ref struct
#endif
;

[PublicAPI]
public delegate R MethodInvoker<I, in A1, out R>(ref I instance, A1 arg1)
#if NET9_0_OR_GREATER
    where I : allows ref struct
    where A1 : allows ref struct
    where R : allows ref struct
#endif
;

[PublicAPI]
public delegate R MethodInvoker<I, in A1, in A2, out R>(ref I instance, A1 arg1, A2 arg2)
#if NET9_0_OR_GREATER
    where I : allows ref struct
    where A1 : allows ref struct
    where A2 : allows ref struct
    where R : allows ref struct
#endif
;

[PublicAPI]
public delegate R MethodInvoker<I, in A1, in A2, in A3, out R>(ref I instance, A1 arg1, A2 arg2, A3 arg3)
#if NET9_0_OR_GREATER
    where I : allows ref struct
    where A1 : allows ref struct
    where A2 : allows ref struct
    where A3 : allows ref struct
    where R : allows ref struct
#endif
;

#endregion