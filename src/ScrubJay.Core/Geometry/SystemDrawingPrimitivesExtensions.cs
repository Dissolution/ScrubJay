namespace ScrubJay.Geometry;

[PublicAPI]
public static class SystemDrawingPrimitivesExtensions
{
    extension(System.Drawing.Point sdPoint)
    {
        public Point<int> ToGeometry() => new(sdPoint.X, sdPoint.Y);
    }

    extension(System.Drawing.PointF sdPointF)
    {
        public Point<float> ToGeometry() => new(sdPointF.X, sdPointF.Y);
    }
    
    extension(System.Drawing.Size sdSize)
    {
        public Size<int> ToGeometry() => new(sdSize.Width, sdSize.Height);
    }

    extension(System.Drawing.SizeF sdSizeF)
    {
        public Size<float> ToGeometry() => new(sdSizeF.Width, sdSizeF.Height);
    }
}