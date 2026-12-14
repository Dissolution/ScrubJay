using System.Xml.Linq;

namespace ScrubJay.Xml;

[PublicAPI]
public static class XElementExtensions
{
    extension(XElement)
    {
        public static Result<XElement, Exception> TryCreate(string? name)
        {
            if (XName.TryCreate(name).IsError(out var error, out var xName))
                return error;
           
            XElement element = new XElement(xName);
            return element;
        }
    }
}