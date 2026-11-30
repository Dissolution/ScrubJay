// Flags Enum default should be None

#pragma warning disable CA1008

using System.Globalization;
using ScrubJay.Text.Building;

namespace ScrubJay.Text;

[PublicAPI]
public enum TextCase
{
    Default = 0,
    Lower,
    Upper,
    Camel,
    Pascal,
    Title,
}

[PublicAPI]
public static class TextCaseExtensions
{
    private static readonly CultureInfo _culture = CultureInfo.CurrentCulture;
    private static readonly TextInfo _textInfo = _culture.TextInfo;

    private static string ToSnakeCase(string str, TextCase textCase)
    {
        using var text = new TextBuilder();
        Option<UnicodeCategory> previousCategory = default;

        int len = str.Length;
        Debug.Assert(len > 0);

        char ch = str[0];

        if (ch == '_')
        {
        }
        else if (textCase is TextCase.Camel or TextCase.Lower)
        {
            ch = char.ToLower(ch, _culture);
        }
        else if (textCase is (TextCase.Upper or TextCase.Pascal or TextCase.Title))
        {
            ch = char.ToUpper(ch, _culture);
        }

        text.Append(ch);

        // The rest
        for (int i = 1; i < len; i++)
        {
            ch = str[i];
            if (ch == '_')
            {
                text.Append('_');
                previousCategory = default;
                continue;
            }

            // transform
            if (textCase is TextCase.Lower)
            {
                ch = char.ToLower(ch, _culture);
            }
            else if (textCase is TextCase.Upper)
            {
                ch = char.ToUpper(ch, _culture);
            }

            // Do we need to insert an underscore?
            var category = char.GetUnicodeCategory(ch);
#pragma warning disable IDE0010
            switch (category)
            {
                case UnicodeCategory.UppercaseLetter:
                case UnicodeCategory.TitlecaseLetter:
                {
                    if ((previousCategory == UnicodeCategory.SpaceSeparator) ||
                        (previousCategory == UnicodeCategory.LowercaseLetter) ||
                        ((previousCategory != UnicodeCategory.DecimalDigitNumber) &&
                            previousCategory && (i > 0) && ((i + 1) < len) && char.IsLower(str[i + 1])))
                    {
                        text.Append('_');
                        if (textCase == TextCase.Title)
                        {
                            ch = char.ToUpper(ch, _culture);
                        }
                    }
                    break;
                }
                case UnicodeCategory.LowercaseLetter:
                case UnicodeCategory.DecimalDigitNumber:
                {
                    if (previousCategory == UnicodeCategory.SpaceSeparator)
                    {
                        text.Append('_');
                        if (textCase == TextCase.Title)
                        {
                            ch = char.ToUpper(ch, _culture);
                        }
                    }
                    break;
                }
                default:
                {
                    if (previousCategory.IsNone())
                    {
                        previousCategory = UnicodeCategory.SpaceSeparator;
                    }
                    continue;
                }
            }

            text.Append(ch);
            previousCategory = category;
        }

        return text.ToString();
    }


    [return: NotNullIfNotNull(nameof(text))]
    public static string? ToCase(this string? str, TextCase caseConvention, bool snake = false)
    {
        if (str is null)
            return null;

        int len = str!.Length;
        if (len == 0)
            return string.Empty;

        if (snake)
            return ToSnakeCase(str, caseConvention);

        switch (caseConvention)
        {
            case TextCase.Lower:
                return _textInfo.ToLower(str);
            case TextCase.Upper:
                return _textInfo.ToUpper(str);
            case TextCase.Camel:
            {
                Span<char> buffer = stackalloc char[len];
                buffer[0] = char.ToLower(str[0], _culture);
                str.AsSpan(1, len - 1).CopyTo(buffer.Slice(1));
                return buffer.AsString();
            }
            case TextCase.Pascal:
            {
                Span<char> buffer = stackalloc char[len];
                buffer[0] = char.ToUpper(str[0], _culture);
                str.AsSpan(1, len - 1).CopyTo(buffer.Slice(1));
                return buffer.AsString();
            }
            case TextCase.Title:
                return _textInfo.ToTitleCase(str);
            case TextCase.Default:
            default:
                return str;
        }
    }
}