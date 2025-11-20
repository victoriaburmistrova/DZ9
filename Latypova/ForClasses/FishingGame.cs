public class FishingGame : IGame
{
    public void Play(string teamName)
    {
        Console.WriteLine($"{teamName} играют в игру Рыбалка");
    }
}