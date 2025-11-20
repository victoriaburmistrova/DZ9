public class BigRaces
{
    private List<IGame> games;
    public BigRaces(List<IGame> games)
    {
        this.games = games;
    }
    public void Start(List<Team> teams)
    {
        foreach (var game in games)
        {
            Console.WriteLine($"\n=== Игра начинается: {game.GetType().Name} ===");
            foreach (var team in teams)
            {
                team.PlayGame(game);
            }
        }
    }
}
