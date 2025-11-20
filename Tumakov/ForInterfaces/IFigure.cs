namespace ForIFigure
{
    public interface IFigure
    {
        void MoveHorizontal(int dx);
        void MoveVertical(int dy);
        void ChangeColor(string newColor);
        void SetVisible(bool visible);
    }
}