using System.Xml;

namespace ScrubJay.Xml;

[PublicAPI]
public static class XmlConvertExtensions
{
    extension(XmlConvert)
    {
        public static Result<string, Exception> TryVerifyNCName(string? name)
            => Result.Try(name, XmlConvert.VerifyNCName!);

        public static Result<string, Exception> TryVerifyXmlChars(string? name)
            => Result.Try(name, XmlConvert.VerifyXmlChars!);
    }
}