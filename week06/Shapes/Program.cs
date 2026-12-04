using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Shapes Project.");
        Console.WriteLine();

        Square square = new Square("red", 4);
        Rectangle rectangle = new Rectangle("green", 2, 4);
        Circle circle = new Circle("yellow", 5);

        // Console.WriteLine($"A {square.GetColor()} square with area {square.GetArea()}");
        // Console.WriteLine($"A {rectangle.GetColor()} rectangle with area {rectangle.GetArea()}");
        // Console.WriteLine($"A {circle.GetColor()} circle with area {circle.GetArea()}");

        List<Shape> shapes = new List<Shape>();
        shapes.Add(square);
        shapes.Add(rectangle);
        shapes.Add(circle);

        foreach (Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area = shape.GetArea();
            Console.WriteLine($"The {color} shape has an area of {area}");
        }
    }
}
