namespace SampleTasks.Corner;

// SX-289 fixture: virtual/abstract base methods overridden in derived classes.
public abstract class Shape
{
    public abstract double Area();
    public virtual string Describe() => "shape";
}

public class Circle : Shape
{
    public double Radius { get; init; }
    public override double Area() => Math.PI * Radius * Radius;
    public override string Describe() => "circle";
}

public static class ShapeReport
{
    public static string Report(Shape shape) => $"{shape.Describe()}: {shape.Area()}";
}
