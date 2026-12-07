namespace ScrubJay.Delegates;

[PublicAPI]
public delegate void RefAction<T>(ref T value)
#if NET9_0_OR_GREATER
    where T : allows ref struct
#endif
;