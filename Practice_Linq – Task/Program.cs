using Newtonsoft.Json;

namespace Practice_Linq___Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "../../../../data/results_2010.json");

            List<FootballGame> games = ReadFromFileJson(path);

            int test_count = games.Count();
            Console.WriteLine($"Test value = {test_count}.");    // 13049
            Query1(games);
            Query2(games);
        }

        static List<FootballGame> ReadFromFileJson(string path)
        {
            var reader = new StreamReader(path);
            string jsondata = reader.ReadToEnd();

            List<FootballGame> games = JsonConvert.DeserializeObject<List<FootballGame>>(jsondata);

            return games;
        }

        static void PrintGame(FootballGame g)
        {
            Console.WriteLine($"{g.Date:dd.MM.yyyy} {g.Home_team} - {g.Away_team}, " +
                $"Score: {g.Home_score} - {g.Away_score}, Country: {g.Country}");
        }

        static void Query1(List<FootballGame> games)
        {

            var selectedGames = games
                .Where(g => g.Country == "Ukraine" && g.Date.Year == 2012);

            Console.WriteLine("\n======================== QUERY 1 ========================");

            foreach (var game in selectedGames)
                PrintGame(game);
        }

        static void Query2(List<FootballGame> games)
        {

            var selectedGames = games
                .Where(g => g.Tournament == "Friendly" && g.Date.Year >= 2020)
                .Where(g => g.Home_team == "Italy" || g.Away_team == "Italy");

            Console.WriteLine("\n======================== QUERY 2 ========================");

            foreach (var game in selectedGames)
                PrintGame(game);
        }
    }
}
