using System.Xml;
using System.Xml.Linq;

namespace ScrubJay.Xml;

[PublicAPI]
public static class XAttributeExtensions
{
    extension(XAttribute)
    {
        public static Result<XAttribute, Exception> TryCreate(string? name, string? content)
        {
            if (XName.TryCreate(name).IsError(out var error, out var xName))
                return error;
            if (XmlConvert.TryVerifyXmlChars(content).IsError(out error, out var xContent))
                return error;
            
            XAttribute attr = new XAttribute(xName, xContent);
            return attr;
        }
    }
}