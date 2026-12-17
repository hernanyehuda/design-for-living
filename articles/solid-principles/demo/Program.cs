Shape[] shapes = [new Rectangle { Width = 4, Height = 3 }, new Circle { Radius = 2 }];
foreach (var shape in shapes) Console.WriteLine($"{shape.GetType().Name}: {shape.Area():F2}");

public abstract class Shape
{
    public abstract double Area();
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public override double Area()
    {
        return Width * Height;
    }
}

public class Circle : Shape
{
    public double Radius { get; set; }

    public override double Area()
    {
        return Math.PI * Radius * Radius;
    }
}
