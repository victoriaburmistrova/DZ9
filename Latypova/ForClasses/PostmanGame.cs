public class PostmanGame : IGame
{
    public void Play(string teamName)
    {
        Console.WriteLine($"{teamName} играют в игру почтальоны");
    }
}