public class Circle : Point
{
    public double Radius { get; private set; }
    public Circle(string color, bool visible, int x, int y, double radius)
        : base(color, visible, x, y)
    {
        Radius = radius;
    }
    public double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
    public override void Print()
    {
        Console.Write("Окружность → ");
        base.Print();
        Console.WriteLine($"Радиус: {Radius}, Площадь: {GetArea():F2}");
    }
}
