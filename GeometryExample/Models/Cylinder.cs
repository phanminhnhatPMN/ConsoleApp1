namespace GeometryExample;

public class Cylinder
{
    public Cylinder(double radius, double height)
    {
        Radius = radius;
        Height = height;
    }

    public double Radius { get; }

    public double Height { get; }

    public double BaseArea { get; private set; }

    public double LateralArea { get; private set; }

    public double TotalArea { get; private set; }

    public double Volume { get; private set; }

    public void Process()
    {
        BaseArea = Radius * Radius * Math.PI;
        LateralArea = 2 * Math.PI * Radius * Height;
        TotalArea = 2 * Math.PI * Radius * (Height + Radius);
        Volume = Math.PI * Radius * Radius * Height;
    }

    public string Result()
    {
        return $"Base: {BaseArea:0.00} ! Lateral: {LateralArea:0.00} ! Total: {TotalArea:0.00} ! Volume: {Volume:0.00}";
    }
}
