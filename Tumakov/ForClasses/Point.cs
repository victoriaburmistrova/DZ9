public class Point : Figure
{
    public Point(string color, bool visible, int x, int y)
        : base(color, visible, x, y)
    { 
    }
    public override void Print()
    {
        Console.Write("Точка → ");
        base.Print();
    }
}
