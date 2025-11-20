using ForIFigure;
public abstract class Figure : IFigure
{
    public string Color { get; private set; }
    public bool IsVisible { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }

    public Figure(string color, bool visible, int x, int y)
    {
        Color = color;
        IsVisible = visible;
        X = x;
        Y = y;
    }

    public void MoveHorizontal(int dx)
    {
        X += dx;
    }

    public void MoveVertical(int dy)
    {
        Y += dy;
    }

    public void ChangeColor(string newColor)
    {
        Color = newColor;
    }

    public void SetVisible(bool visible)
    {
        IsVisible = visible;
    }
    public virtual void Print()
    {
        string visibleText = IsVisible ? "видимый" : "невидимый";

        Console.WriteLine($"Цвет: {Color}, Состояние: {visibleText}, X: {X}, Y: {Y}");
    }

}
