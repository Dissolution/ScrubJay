using ScrubJay.Utilities;

namespace ScrubJay.Extensions;

[PublicAPI]
public static class RangeExtensions
{
    extension(Range range)
    {
        public string ToString(RangeFormat format)
        {
            switch (format)
            {
                case RangeFormat.Interval:
                {
                    return $"[{range.Start}, {range.End})";
                }
                case RangeFormat.Declaration:
                {
                    return $"{range.Start}..{range.End}";
                }
                case RangeFormat.Default:
                default:
                {
                    return range.ToString();
                }
            }
        }
    }
}