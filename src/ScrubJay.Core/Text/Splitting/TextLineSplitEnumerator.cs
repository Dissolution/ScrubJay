using System.Buffers;

namespace ScrubJay.Text.Splitting;

[PublicAPI]
public ref struct TextLineSplitEnumerator :
    IEnumerator<Range>,
#if NET9_0_OR_GREATER
    IEnumerator<text>,
#endif
    IEnumerator, IDisposable
{
    private readonly text _sourceText;

    private int _scanStartIndex = 0;
    private int _currentSliceStartIndex = 0;
    private int _currentSliceExcEndIndex = 0;

    readonly object IEnumerator.Current => CurrentRange;
    readonly Range IEnumerator<Range>.Current => CurrentRange;
#if NET9_0_OR_GREATER
    readonly text IEnumerator<text>.Current => CurrentText;
#endif

    public readonly Range CurrentRange => new(_currentSliceStartIndex, _currentSliceExcEndIndex);
    public readonly text CurrentText => _sourceText[CurrentRange];

    public TextLineSplitEnumerator(text sourceText)
    {
        _sourceText = sourceText;
    }

    /// <summary>
    /// Advances the enumerator to the next element of the enumeration.
    /// </summary>
    /// <returns><see langword="true"/> if the enumerator was successfully advanced to the next element; <see langword="false"/> if the enumerator has passed the end of the enumeration.</returns>
    public bool MoveNext()
    {
        if (_scanStartIndex >= _sourceText.Length)
            return false;

        // scan for a \n
        _currentSliceStartIndex = _scanStartIndex;

        int nlIndex = _sourceText[_scanStartIndex..].IndexOf('\n');
        if (nlIndex == -1)
        {
            // this is the last chunk
            _currentSliceExcEndIndex = _sourceText.Length;
            _scanStartIndex = _sourceText.Length;
        }
        else
        {
            // stop at this chunk

            _currentSliceExcEndIndex = _currentSliceStartIndex + nlIndex;
            // remove leading \r
            if (nlIndex > 0 && _sourceText[nlIndex - 1] == '\r')
            {
                _currentSliceExcEndIndex--;
            }

            _scanStartIndex = _currentSliceStartIndex + nlIndex + 1;
        }

        return true;
    }

    public void Reset()
    {
        _scanStartIndex = _currentSliceStartIndex = _currentSliceExcEndIndex = 0;
    }

    readonly void IDisposable.Dispose() { } // do nothing
}