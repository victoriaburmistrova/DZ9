public class MouseGame : IGame
{
    public void Play(string teamName)
    {
        Console.WriteLine($"{teamName} играют в игру Мышеловка");
    }
}