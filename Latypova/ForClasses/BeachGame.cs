public class BeachGame : IGame
{
    public void Play(string teamName)
    {
        Console.WriteLine($"{teamName} играют в игру Пляж!");
    }
}