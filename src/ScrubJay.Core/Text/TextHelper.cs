#pragma warning disable CA1034, CA1045, CA1062, CA1200
#pragma warning disable IDE0060, IDE0022
#pragma warning disable CA1307
// ReSharper disable EntityNameCapturedOnly.Global
// ReSharper disable ArrangeMethodOrOperatorBody
// ReSharper disable InvokeAsExtensionMethod


namespace ScrubJay.Text;

/// <summary>
/// Methods for efficiently working on textual types (<see cref="char"/>, <see cref="string"/>, <see cref="text">ReadOnlySpan&lt;char&gt;</see>
/// </summary>
[PublicAPI]
public static class TextHelper
{
#region Unboxing

    public static bool CanUnboxText(object? obj)
    {
        return obj switch
        {
            char or string or char[] or ReadOnlyMemory<char> => true,
            _ => false,
        };
    }

    public static bool TryUnboxText(object? obj, out text text)
    {
        if (obj is char)
        {
            ref char ch = ref Unsafe.Unbox<char>(obj);
            text = ch.AsSpan();
            return true;
        }

        if (obj is string str)
        {
            text = str.AsSpan();
            return true;
        }

        if (obj is char[] chars)
        {
            text = chars.AsSpan();
            return true;
        }

        if (obj is ReadOnlyMemory<char> memory)
        {
            text = memory.Span;
            return true;
        }

        text = default;
        return false;
    }

#endregion



#region Contains

    public static bool Contains(string? str, char match, StringComparison comparison = StringComparison.Ordinal)
    {
        if (str is null)
            return false;
        return str.Contains(match, comparison);
    }

    public static bool Contains(string? str, string? match, StringComparison comparison = StringComparison.Ordinal)
    {
        if (str is null || match is null)
            return false;
        return MemoryExtensions.Contains(str.AsSpan(), match.AsSpan(), comparison);
    }

    public static bool Contains(string? str, text match, StringComparison comparison = StringComparison.Ordinal)
    {
        if (str is null)
            return false;
        return MemoryExtensions.Contains(str.AsSpan(), match, comparison);
    }

    public static bool Contains(text text, char match, StringComparison comparison = StringComparison.Ordinal)
    {
        return MemoryExtensions.Contains(text, match.AsSpan(), comparison);
    }

    public static bool Contains(text text, string? match, StringComparison comparison = StringComparison.Ordinal)
    {
        if (match is null)
            return false;
        return MemoryExtensions.Contains(text, match.AsSpan(), comparison);
    }

    public static bool Contains(text text, text match, StringComparison comparison = StringComparison.Ordinal)
    {
        return MemoryExtensions.Contains(text, match, comparison);
    }

#endregion

#region StartsWith

    public static bool StartsWith(string? str, string? match, StringComparison comparison = StringComparison.Ordinal)
    {
        if (str is null || match is null)
            return false;
        return MemoryExtensions.StartsWith(str.AsSpan(), match.AsSpan(), comparison);
    }

    public static bool StartsWith(string? str, text match, StringComparison comparison = StringComparison.Ordinal)
    {
        if (str is null)
            return false;
        return MemoryExtensions.StartsWith(str.AsSpan(), match, comparison);
    }

    public static bool StartsWith(text text, string? match, StringComparison comparison = StringComparison.Ordinal)
    {
        if (match is null)
            return false;
        return MemoryExtensions.StartsWith(text, match.AsSpan(), comparison);
    }

    public static bool StartsWith(text text, text match, StringComparison comparison = StringComparison.Ordinal)
    {
        return MemoryExtensions.StartsWith(text, match, comparison);
    }

#endregion

#region EndsWith

    public static bool EndsWith(string? str, string? match, StringComparison comparison = StringComparison.Ordinal)
    {
        if (str is null || match is null)
            return false;
        return MemoryExtensions.EndsWith(str.AsSpan(), match.AsSpan(), comparison);
    }

    public static bool EndsWith(string? str, text match, StringComparison comparison = StringComparison.Ordinal)
    {
        if (str is null)
            return false;
        return MemoryExtensions.EndsWith(str.AsSpan(), match, comparison);
    }

    public static bool EndsWith(text text, string? match, StringComparison comparison = StringComparison.Ordinal)
    {
        if (match is null)
            return false;
        return MemoryExtensions.EndsWith(text, match.AsSpan(), comparison);
    }

    public static bool EndsWith(text text, text match, StringComparison comparison = StringComparison.Ordinal)
    {
        return MemoryExtensions.EndsWith(text, match, comparison);
    }

#endregion


#region Misc.

    public static string Repeat(int count, char ch)
    {
        if (count < 0)
            return string.Empty;
        return new string(ch, count);
    }

    public static string Repeat(int count, scoped text text)
    {
        int textLength = text.Length;
        int totalLength = count * textLength;
        if (totalLength <= 0)
            return string.Empty;
        Span<char> buffer = stackalloc char[totalLength];
        int i = 0;
        do
        {
            text.CopyTo(buffer[i..]);
            i += textLength;
        } while (i < totalLength);
        return buffer.AsString();
    }
//

#endregion

    public static int LevenshteinDistance(text source, text target)
    {
        int sourceLen = source.Length;
        int targetLen = target.Length;

        // Fast check for either being empty
        if (sourceLen == 0)
            return targetLen;
        if (targetLen == 0)
            return sourceLen;

//        // remove any common starting ending characters
//        var startIndex = 0;
//        while (startIndex < sourceLen &&
//            startIndex < targetLen &&
//            source[startIndex] == target[startIndex])
//        {
//            startIndex++;
//        }
//
//        // fast check for ending
//        if (startIndex >= sourceLen || startIndex >= targetLen)
//        {
//            return Math.Abs(sourceLen - targetLen);
//        }
//
//        // remove any common ending characters
//        while (startIndex < sourceLen &&
//            startIndex < targetLen &&
//            source[sourceLen - 1] == target[targetLen - 1])
//        {
//            sourceLen--;
//            targetLen--;
//        }
//
//        if (sourceLen)
//
//        var sourceLength = sourceLen - startIndex;
//        var targetLength = targetLen - startIndex;
//
//        source = source.Slice(startIndex, sourceLength);
//        target = target.Slice(startIndex, targetLength);

        Span<int> previousRow = stackalloc int[target.Length + 1];

        for (int i = 1; i <= targetLen; ++i)
        {
            previousRow[i] = i;
        }

        for (int i = 1; i <= sourceLen; ++i)
        {
            int previousDiagonal = previousRow[0];
            int previousColumn = previousRow[0]++;
            char sourceChar = source[i - 1];

            for (int j = 1; j <= targetLen; ++j)
            {
                int localCost = previousDiagonal;
                int deletionCost = previousRow[j];
                if (sourceChar != target[j - 1])
                {
                    // The conditional jumps associated with Math.Min only execute
                    // if the source character is not equal to the target character.
                    localCost = int.Min(previousColumn, localCost);
                    localCost = int.Min(deletionCost, localCost);
                    localCost++;
                }
                previousColumn = localCost;
                previousRow[j] = localCost;
                previousDiagonal = deletionCost;
            }
        }

        return previousRow[target.Length];
    }
}