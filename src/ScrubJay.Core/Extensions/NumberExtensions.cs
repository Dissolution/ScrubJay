using System.Globalization;
using ScrubJay.Math;

namespace ScrubJay.Extensions;

[PublicAPI]
public static class NumberExtensions
{
    extension<N>(N)
        where N : INumber<N>
    {
        public static N Two => N.One + N.One;
        
        public static N FromFloat<F>(F value, OverflowMode overflowMode, MidpointRounding? midpointRounding, int? digits)
            where F : IFloatingPoint<F>
        {
            F rounded;

            if (midpointRounding.TryGetValue(out var rounding))
            {
                if (digits.TryGetValue(out var d))
                {
                    rounded = F.Round(value, d, rounding);
                }
                else
                {
                    rounded = F.Round(value, rounding);
                }
            }
            else
            {
                rounded = value;
            }

            return overflowMode switch
            {
                OverflowMode.Truncated => N.CreateTruncating(rounded),
                OverflowMode.Checked => N.CreateChecked(rounded),
                OverflowMode.Saturated => N.CreateSaturating(rounded),
                _ => N.CreateTruncating(rounded),
            };
        }
    }
    
    extension(NumberStyles)
    {
        public static NumberStyles Default<N>()
            where N : INumberBase<N>
        {
            if (typeof(N).IsAssignableTo(typeof(IBinaryInteger<>)))
                return NumberStyles.Integer;
            if (typeof(N).IsAssignableTo(typeof(IFloatingPoint<>)))
                return NumberStyles.AllowThousands | NumberStyles.Float;
            return NumberStyles.Number;
        }
    }
}