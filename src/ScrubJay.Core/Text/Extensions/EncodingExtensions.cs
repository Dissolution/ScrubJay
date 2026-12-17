namespace ScrubJay.Text.Extensions;

public static class EncodingExtensions
{
    extension(Encoding encoding)
    {
        public Result<string, Exception> TryGetString(Span<byte> bytes)
        {
            try
            {
                return encoding.GetString(bytes);
            }
            catch (Exception ex)
            {
                return ex;
            }
        }
    }
}