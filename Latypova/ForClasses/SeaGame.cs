public class SeaGame : IGame
{
    public void Play(string teamName)
    {
        Console.WriteLine($"{teamName} играют в игру Море");
    }
}