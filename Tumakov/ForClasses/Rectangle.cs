public class Rectangle : Point
{
    public double Width { get; private set; }
    public double Height { get; private set; }
    public Rectangle(string color, bool visible, int x, int y, double width, double height)
        : base(color, visible, x, y)
    {
        Width = width;
        Height = height;
    }
    public double GetArea()
    {
        return Width * Height;
    }
    public override void Print()
    {
        Console.Write("Прямоугольник → ");
        base.Print();
        Console.WriteLine($"Ширина: {Width}, Высота: {Height}, Площадь: {GetArea()}");
    }
}
