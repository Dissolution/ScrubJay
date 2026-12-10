namespace ScrubJay.Reflection.Shaping;

[PublicAPI]
public partial class Clay
{
    public static ref ClayTypes.NoInstance NoInstance => ref ClayTypes.NoInstance.Default;
    public static readonly ClayTypes.Void Void;

}