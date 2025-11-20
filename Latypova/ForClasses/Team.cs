public class Team
{
    public string Name { get; }
    public int Members { get; } 

    public Team(string name, int members = 15) 
    {
        Name = name;
        Members = members;
    }

    public void PlayGame(IGame game)
    {
        Console.WriteLine($"{Name} ({Members} человек) играют в {game.GetType().Name}!");
    }
}
