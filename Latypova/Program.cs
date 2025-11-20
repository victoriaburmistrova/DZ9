using System.Text;
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("Введите названия 4 команд:");
        List<Team> teams = new List<Team>();
        for (int i = 1; i <= 4; i++)
        {
            Console.Write($"Команда {i}: ");
            string name = Console.ReadLine();
            teams.Add(new Team(name));
        }
        List<IGame> games = new List<IGame>()
        {
            new BeachGame(),
            new MouseGame(),
            new SeaGame(),
            new FishingGame(),
            new PostmanGame(),
            new SlideGame(),
        };
        BigRaces show = new BigRaces(games);
        Console.WriteLine("\n=== Большие Гонки начинаются! ===");
        show.Start(teams);
    }
}
