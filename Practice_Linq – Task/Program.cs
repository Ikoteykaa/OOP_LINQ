using Newtonsoft.Json;

namespace Practice_Linq___Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Шлях рахується від папки з .exe (bin/Debug/net10.0), тому програма
            // однаково запускається і з Visual Studio, і командою dotnet run
            string path = Path.Combine(AppContext.BaseDirectory, "../../../../data/results_2010.json");

            List<FootballGame> games = ReadFromFileJson(path);

            int test_count = games.Count();
            Console.WriteLine($"Test value = {test_count}.");    // 13049

            Query1(games);
            Query2(games);
            Query3(games);
            Query4(games);
            Query5(games);
            Query6(games);
            Query7(games);
            Query8(games);
            Query9(games);
            Query10(games);
            Query11(games);
            Query12(games);
            Query13(games);
            Query14(games);
            Query15(games);
        }

        // Десеріалізація json-файлу у колекцію List<FootballGame>
        static List<FootballGame> ReadFromFileJson(string path)
        {

            var reader = new StreamReader(path);
            string jsondata = reader.ReadToEnd();

            List<FootballGame> games = JsonConvert.DeserializeObject<List<FootballGame>>(jsondata);

            return games;

        }

        // Вивід одного матчу на екран
        static void PrintGame(FootballGame g)
        {
            Console.WriteLine($"{g.Date:dd.MM.yyyy} {g.Home_team} - {g.Away_team}, " +
                $"Score: {g.Home_score} - {g.Away_score}, Country: {g.Country}");
        }

        // Запит 1
        static void Query1(List<FootballGame> games)
        {
            //Query 1: Вивести всі матчі, які відбулися в Україні у 2012 році.

            var selectedGames = games
                .Where(g => g.Country == "Ukraine" && g.Date.Year == 2012);

            // Результат
            Console.WriteLine("\n======================== QUERY 1 ========================");

            foreach (var game in selectedGames)
                PrintGame(game);
        }

        // Запит 2
        static void Query2(List<FootballGame> games)
        {
            //Query 2: Вивести Friendly матчі збірної Італії, які вона провела з 2020 року.

            var selectedGames = games
                .Where(g => g.Tournament == "Friendly" && g.Date.Year >= 2020)
                .Where(g => g.Home_team == "Italy" || g.Away_team == "Italy");

            // Результат
            Console.WriteLine("\n======================== QUERY 2 ========================");

            foreach (var game in selectedGames)
                PrintGame(game);
        }

        // Запит 3
        static void Query3(List<FootballGame> games)
        {
            //Query 3: Вивести всі домашні матчі збірної Франції за 2021 рік, де вона зіграла у нічию.

            var selectedGames = games
                .Where(g => g.Home_team == "France" && g.Country == "France")
                .Where(g => g.Date.Year == 2021 && g.Home_score == g.Away_score);

            // Результат
            Console.WriteLine("\n======================== QUERY 3 ========================");

            foreach (var game in selectedGames)
                PrintGame(game);
        }

        // Запит 4
        static void Query4(List<FootballGame> games)
        {
            //Query 4: Вивести всі матчі збірної Германії з 2018 року по 2020 рік (включно), в яких вона на виїзді програла.

            // На виїзді – будь-який матч не в Німеччині, у тому числі на нейтральному полі
            var selectedGames = games
                .Where(g => g.Date.Year >= 2018 && g.Date.Year <= 2020)
                .Where(g => g.Country != "Germany")
                .Where(g => g.Away_team == "Germany" && g.Away_score < g.Home_score
                         || g.Home_team == "Germany" && g.Home_score < g.Away_score);

            // Результат
            Console.WriteLine("\n======================== QUERY 4 ========================");

            foreach (var game in selectedGames)
                PrintGame(game);
        }

        // Запит 5
        static void Query5(List<FootballGame> games)
        {
            //Query 5: Вивести всі кваліфікаційні матчі (UEFA Euro qualification), які відбулися у Києві чи у Харкові, а також за умови перемоги української збірної.

            var selectedGames = games
                .Where(g => g.Tournament == "UEFA Euro qualification")
                .Where(g => g.City == "Kyiv" || g.City == "Kharkiv")
                .Where(g => g.Home_team == "Ukraine" && g.Home_score > g.Away_score
                         || g.Away_team == "Ukraine" && g.Away_score > g.Home_score);

            // Результат
            Console.WriteLine("\n======================== QUERY 5 ========================");

            foreach (var game in selectedGames)
                PrintGame(game);
        }

        // Запит 6
        static void Query6(List<FootballGame> games)
        {
            //Query 6: Вивести всі матчі останнього чемпіоната світу з футболу (FIFA World Cup), починаючи з чвертьфіналів (тобто останні 8 матчів).
            //Матчі мають відображатися від фіналу до чвертьфіналів (тобто у зворотній послідовності).

            // Найновіші 8 матчів чемпіонату світу – це фінал, матч за 3 місце, півфінали та чвертьфінали
            var selectedGames = games
                .Where(g => g.Tournament == "FIFA World Cup")
                .OrderByDescending(g => g.Date)
                .Take(8);

            // Результат
            Console.WriteLine("\n======================== QUERY 6 ========================");

            foreach (var game in selectedGames)
                PrintGame(game);
        }

        // Запит 7
        static void Query7(List<FootballGame> games)
        {
            //Query 7: Вивести перший матч у 2023 році, в якому збірна України виграла.

            FootballGame? g = games
                .Where(x => x.Date.Year == 2023)
                .FirstOrDefault(x => x.Home_team == "Ukraine" && x.Home_score > x.Away_score
                                  || x.Away_team == "Ukraine" && x.Away_score > x.Home_score);

            // Результат
            Console.WriteLine("\n======================== QUERY 7 ========================");

            if (g != null)
                PrintGame(g);
            else
                Console.WriteLine("Матч не знайдено.");
        }

        // Запит 8
        static void Query8(List<FootballGame> games)
        {
            //Query 8: Перетворити всі матчі Євро-2012 (UEFA Euro), які відбулися в Україні, на матчі з наступними властивостями:
            // MatchYear - рік матчу, Team1 - назва приймаючої команди, Team2 - назва гостьової команди, Goals - сума всіх голів за матч

            var selectedGames = games
                .Where(g => g.Tournament == "UEFA Euro" && g.Date.Year == 2012)
                .Where(g => g.Country == "Ukraine")
                .Select(g => new
                {
                    MatchYear = g.Date.Year,
                    Team1 = g.Home_team,
                    Team2 = g.Away_team,
                    Goals = g.Home_score + g.Away_score
                });

            // Результат
            Console.WriteLine("\n======================== QUERY 8 ========================");

            foreach (var game in selectedGames)
                Console.WriteLine($"{game.MatchYear} {game.Team1} - {game.Team2}, Goals: {game.Goals}");
        }

        // Запит 9
        static void Query9(List<FootballGame> games)
        {
            //Query 9: Перетворити всі матчі UEFA Nations League у 2023 році на матчі з наступними властивостями:
            // MatchYear - рік матчу, Game - назви обох команд через дефіс (першою - Home_team), Result - результат для першої команди (Win, Loss, Draw)

            var selectedGames = games
                .Where(g => g.Tournament == "UEFA Nations League" && g.Date.Year == 2023)
                .Select(g => new
                {
                    MatchYear = g.Date.Year,
                    Game = $"{g.Home_team}-{g.Away_team}",
                    Result = g.Home_score > g.Away_score ? "Win"
                           : g.Home_score < g.Away_score ? "Loss"
                           : "Draw"
                });

            // Результат
            Console.WriteLine("\n======================== QUERY 9 ========================");

            foreach (var game in selectedGames)
                Console.WriteLine($"{game.MatchYear} {game.Game}, Result for team1: {game.Result}");
        }

        // Запит 10
        static void Query10(List<FootballGame> games)
        {
            //Query 10: Вивести з 5-го по 10-тий (включно) матчі Gold Cup, які відбулися у липні 2023 р.

            var selectedGames = games
                .Where(g => g.Tournament == "Gold Cup")
                .Where(g => g.Date.Year == 2023 && g.Date.Month == 7)
                .Skip(4)
                .Take(6);

            // Результат
            Console.WriteLine("\n======================== QUERY 10 ========================");

            foreach (var game in selectedGames)
                PrintGame(game);
        }

        // Запит 11
        static void Query11(List<FootballGame> games)
        {
            //Query 11: Вивести 10 країн (без повторів) з сортуваннях від A до Z, в яких проводилися матчі у 2020 році.

            var selectedCountries = games
                .Where(g => g.Date.Year == 2020)
                .Select(g => g.Country)
                .Distinct()
                .OrderBy(country => country)
                .Take(10);

            // Результат
            Console.WriteLine("\n======================== QUERY 11 ========================");

            foreach (var country in selectedCountries)
                Console.WriteLine(country);
        }

        // Запит 12
        static void Query12(List<FootballGame> games)
        {
            //Query 12: Вивести назви турнірів, кількість ігор яких з 2022 року більша за 200. Турніри відсортувати за кількістю ігор за спаданням.
            //Вихідні турніри повині мати властивості: Tournament - назва турніру, Count - кількість ігор.

            var selectedTournaments = games
                .Where(g => g.Date.Year >= 2022)
                .GroupBy(g => g.Tournament)
                .Select(group => new
                {
                    Tournament = group.Key,
                    Count = group.Count()
                })
                .Where(t => t.Count > 200)
                .OrderByDescending(t => t.Count);

            // Результат
            Console.WriteLine("\n======================== QUERY 12 ========================");

            foreach (var t in selectedTournaments)
                Console.WriteLine($"{t.Tournament} - {t.Count}");
        }

        // Запит 13
        static void Query13(List<FootballGame> games)
        {
            //Query 13: Вивести ТОП-3 найпопулярніши країни для проведення матчів на нейтральному полі.
            //Вихідні країни повині мати властивості: Country - назва країни, Count - кількість ігор.

            var selectedCountries = games
                .Where(g => g.Neutral)
                .GroupBy(g => g.Country)
                .Select(group => new
                {
                    Country = group.Key,
                    Count = group.Count()
                })
                .OrderByDescending(c => c.Count)
                .Take(3);

            // Результат
            Console.WriteLine("\n======================== QUERY 13 ========================");

            foreach (var c in selectedCountries)
                Console.WriteLine($"{c.Country} - {c.Count}");
        }

        // Запит 14
        static void Query14(List<FootballGame> games)
        {
            //Query 14: Вивести ТОП-5 турнірів за середньою результативністю (результативність - сума забитих м'ячів).
            //Вихідні турніри повині мати властивості: Tournament - назва турніру, AvgGoals - середня результативність.

            var selectedTournaments = games
                .GroupBy(g => g.Tournament)
                .Select(group => new
                {
                    Tournament = group.Key,
                    AvgGoals = group.Average(g => g.Home_score + g.Away_score)
                })
                .OrderByDescending(t => t.AvgGoals)
                .Take(5);

            // Результат
            Console.WriteLine("\n======================== QUERY 14 ========================");

            foreach (var t in selectedTournaments)
                Console.WriteLine($"{t.Tournament} - {t.AvgGoals:F2}");
        }

        // Запит 15 (**)
        static void Query15(List<FootballGame> games)
        {
            //Query 15: Вивести команди відсортовані за алфавітом, які за вечь час зіграли всього 1 гру.
            //Вихідні команди повині мати властивості: Team - назва команди, Count - кількість ігор.

            // Кожен матч дає дві команди, тому SelectMany збирає їх в один список назв
            var selectedTeams = games
                .SelectMany(g => new[] { g.Home_team, g.Away_team })
                .GroupBy(team => team)
                .Select(group => new
                {
                    Team = group.Key,
                    Count = group.Count()
                })
                .Where(t => t.Count == 1)
                .OrderBy(t => t.Team);

            // Результат
            Console.WriteLine("\n======================== QUERY 15 ========================");

            foreach (var t in selectedTeams)
                Console.WriteLine($"{t.Team} - {t.Count}");
        }

    }
}

