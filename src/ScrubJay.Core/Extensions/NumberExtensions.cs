using System.Globalization;

namespace ScrubJay.Extensions;

[PublicAPI]
public static class NumberExtensions
{
    extension<N>(N)
        where N : INumberBase<N>
    {
        public static N Floor<F>(F fp)
            where F : IFloatingPoint<F>
        {
            var bottom = F.Round(fp, 0, MidpointRounding.ToNegativeInfinity);
            return N.CreateChecked(bottom);
        }

        public static N Ceiling<F>(F fp)
            where F : IFloatingPoint<F>
        {
            var top = F.Round(fp, 0, MidpointRounding.ToPositiveInfinity);
            return N.CreateChecked(top);
        }

        public static N Round<F>(F fp)
            where F : IFloatingPoint<F>
            => N.CreateChecked(F.Round(fp));

        public static N Round<F>(F fp, int digits)
            where F : IFloatingPoint<F>
            => N.CreateChecked(F.Round(fp, digits));

        public static N Round<F>(F fp, MidpointRounding rounding)
            where F : IFloatingPoint<F>
            => N.CreateChecked(F.Round(fp, rounding));
        
        public static N Round<F>(F fp, int digits, MidpointRounding rounding)
            where F : IFloatingPoint<F>
            => N.CreateChecked(F.Round(fp, digits, rounding));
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