public class MyNewGame : IGame
{
    public void Play(string teamName)
    {
        Console.WriteLine($"{teamName} играют в мою новую игру");
    }
}