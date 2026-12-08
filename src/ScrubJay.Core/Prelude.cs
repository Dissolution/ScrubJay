global using static ScrubJay.Prelude;

using ScrubJay.Text;

namespace ScrubJay;

[PublicAPI]
public static class Prelude
{
    public static string F(
        [HandlesResourceDisposal] Interpolator interpolatedText)
    {
        return interpolatedText.ToStringAndDispose();
    }
}