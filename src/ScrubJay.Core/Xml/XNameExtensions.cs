using System.Xml;
using System.Xml.Linq;

namespace ScrubJay.Xml;

[PublicAPI]
public static class XNameExtensions
{
    extension(XName)
    {
        public static Result<XName, Exception> TryCreate(string? name) 
            => XmlConvert.TryVerifyNCName(name).Select(static n => (XName)n);
    }
}