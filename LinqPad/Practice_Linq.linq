<Query Kind="Program">
  <Namespace>System.Text.Json</Namespace>
</Query>

void Main()
{
    // Файл лежить у папці data поруч із папкою LinqPad
    string path = Path.Combine(Path.GetDirectoryName(Util.CurrentQueryPath), "..", "data", "results_2010.json");

    List<FootballGame> games = ReadFromFileJson(path);

    games.Count().Dump("Test value");    // 13049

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
List<FootballGame> ReadFromFileJson(string path)
{
    string jsondata = File.ReadAllText(path);

    // У json ключі з малої літери (home_team), а властивості класу – з великої (Home_team)
    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

    return JsonSerializer.Deserialize<List<FootballGame>>(jsondata, options);
}

// Запит 1
void Query1(List<FootballGame> games)
{
    //Query 1: Вивести всі матчі, які відбулися в Україні у 2012 році.

    var selectedGames = games
        .Where(g => g.Country == "Ukraine" && g.Date.Year == 2012);

    selectedGames.Dump("Query 1: Вивести всі матчі, які відбулися в Україні у 2012 році");
}

// Запит 2
void Query2(List<FootballGame> games)
{
    //Query 2: Вивести Friendly матчі збірної Італії, які вона провела з 2020 року.

    var selectedGames = games
        .Where(g => g.Tournament == "Friendly" && g.Date.Year >= 2020)
        .Where(g => g.Home_team == "Italy" || g.Away_team == "Italy");

    selectedGames.Dump("Query 2: Вивести Friendly матчі збірної Італії, які вона провела з 2020 року");
}

// Запит 3
void Query3(List<FootballGame> games)
{
    //Query 3: Вивести всі домашні матчі збірної Франції за 2021 рік, де вона зіграла у нічию.

    var selectedGames = games
        .Where(g => g.Home_team == "France" && g.Country == "France")
        .Where(g => g.Date.Year == 2021 && g.Home_score == g.Away_score);

    selectedGames.Dump("Query 3: Вивести всі домашні матчі збірної Франції за 2021 рік, де вона зіграла у нічию");
}

// Запит 4
void Query4(List<FootballGame> games)
{
    //Query 4: Вивести всі матчі збірної Германії з 2018 року по 2020 рік (включно), в яких вона на виїзді програла.

    // На виїзді – будь-який матч не в Німеччині, у тому числі на нейтральному полі
    var selectedGames = games
        .Where(g => g.Date.Year >= 2018 && g.Date.Year <= 2020)
        .Where(g => g.Country != "Germany")
        .Where(g => g.Away_team == "Germany" && g.Away_score < g.Home_score
                 || g.Home_team == "Germany" && g.Home_score < g.Away_score);

    selectedGames.Dump("Query 4: Вивести всі матчі збірної Германії з 2018 року по 2020 рік (включно), в яких вона на виїзді програла");
}

// Запит 5
void Query5(List<FootballGame> games)
{
    //Query 5: Вивести всі кваліфікаційні матчі (UEFA Euro qualification), які відбулися у Києві чи у Харкові, а також за умови перемоги української збірної.

    var selectedGames = games
        .Where(g => g.Tournament == "UEFA Euro qualification")
        .Where(g => g.City == "Kyiv" || g.City == "Kharkiv")
        .Where(g => g.Home_team == "Ukraine" && g.Home_score > g.Away_score
                 || g.Away_team == "Ukraine" && g.Away_score > g.Home_score);

    selectedGames.Dump("Query 5: Вивести всі кваліфікаційні матчі (UEFA Euro qualification), які відбулися у Києві чи у Харкові, а також за умови перемоги української збірної");
}

// Запит 6
void Query6(List<FootballGame> games)
{
    //Query 6: Вивести всі матчі останнього чемпіонату світу з футболу (FIFA World Cup), починаючи з чвертьфіналів (тобто останні 8 матчів).
    //Матчі мають відображатися від фіналу до чвертьфіналів (тобто у зворотній послідовності).

    // Найновіші 8 матчів чемпіонату світу – це фінал, матч за 3 місце, півфінали та чвертьфінали
    var selectedGames = games
        .Where(g => g.Tournament == "FIFA World Cup")
        .OrderByDescending(g => g.Date)
        .Take(8);

    selectedGames.Dump("Query 6: Вивести всі матчі останнього чемпіонату світу з футболу (FIFA World Cup), починаючи з чвертьфіналів (тобто останні 8 матчів)");
}

// Запит 7
void Query7(List<FootballGame> games)
{
    //Query 7: Вивести перший матч у 2023 році, в якому збірна України виграла.

    FootballGame? g = games
        .Where(x => x.Date.Year == 2023)
        .FirstOrDefault(x => x.Home_team == "Ukraine" && x.Home_score > x.Away_score
                          || x.Away_team == "Ukraine" && x.Away_score > x.Home_score);

    g.Dump("Query 7: Вивести перший матч у 2023 році, в якому збірна України виграла");
}

// Запит 8
void Query8(List<FootballGame> games)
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

    selectedGames.Dump("Query 8: Перетворити всі матчі Євро-2012 (UEFA Euro), які відбулися в Україні, на матчі з наступними властивостями: MatchYear - рік матчу, Team1 - назва приймаючої команди, Team2 - назва гостьової команди, Goals - сума всіх голів за матч");
}

// Запит 9
void Query9(List<FootballGame> games)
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

    selectedGames.Dump("Query 9: Перетворити всі матчі UEFA Nations League у 2023 році на матчі з наступними властивостями: MatchYear - рік матчу, Game - назви обох команд через дефіс (першою - Home_team), Result - результат для першої команди (Win, Loss, Draw)");
}

// Запит 10
void Query10(List<FootballGame> games)
{
    //Query 10: Вивести з 5-го по 10-тий (включно) матчі Gold Cup, які відбулися у липні 2023 р.

    var selectedGames = games
        .Where(g => g.Tournament == "Gold Cup")
        .Where(g => g.Date.Year == 2023 && g.Date.Month == 7)
        .Skip(4)
        .Take(6);

    selectedGames.Dump("Query 10: Вивести з 5-го по 10-тий (включно) матчі Gold Cup, які відбулися у липні 2023 р");
}

// Запит 11
void Query11(List<FootballGame> games)
{
    //Query 11: Вивести 10 країн (без повторів) з сортуванням від A до Z, в яких проводилися матчі у 2020 році.

    var selectedCountries = games
        .Where(g => g.Date.Year == 2020)
        .Select(g => g.Country)
        .Distinct()
        .OrderBy(country => country)
        .Take(10);

    selectedCountries.Dump("Query 11: Вивести 10 країн (без повторів) з сортуванням від A до Z, в яких проводилися матчі у 2020 році");
}

// Запит 12
void Query12(List<FootballGame> games)
{
    //Query 12: Вивести назви турнірів, кількість ігор яких з 2022 року більша за 200. Турніри відсортувати за кількістю ігор за спаданням.
    //Вихідні турніри повинні мати властивості: Tournament - назва турніру, Count - кількість ігор.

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

    selectedTournaments.Dump("Query 12: Вивести назви турнірів, кількість ігор яких з 2022 року більша за 200");
}

// Запит 13
void Query13(List<FootballGame> games)
{
    //Query 13: Вивести ТОП-3 найпопулярніші країни для проведення матчів на нейтральному полі.
    //Вихідні країни повинні мати властивості: Country - назва країни, Count - кількість ігор.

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

    selectedCountries.Dump("Query 13: Вивести ТОП-3 найпопулярніші країни для проведення матчів на нейтральному полі");
}

// Запит 14
void Query14(List<FootballGame> games)
{
    //Query 14: Вивести ТОП-5 турнірів за середньою результативністю (результативність - сума забитих м'ячів).
    //Вихідні турніри повинні мати властивості: Tournament - назва турніру, AvgGoals - середня результативність.

    var selectedTournaments = games
        .GroupBy(g => g.Tournament)
        .Select(group => new
        {
            Tournament = group.Key,
            AvgGoals = group.Average(g => g.Home_score + g.Away_score)
        })
        .OrderByDescending(t => t.AvgGoals)
        .Take(5);

    selectedTournaments.Dump("Query 14: Вивести ТОП-5 турнірів за середньою результативністю (результативність - сума забитих м'ячів)");
}

// Запит 15
void Query15(List<FootballGame> games)
{
    //Query 15: Вивести команди відсортовані за алфавітом, які за весь час зіграли всього 1 гру.
    //Вихідні команди повинні мати властивості: Team - назва команди, Count - кількість ігор.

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

    selectedTeams.Dump("Query 15: Вивести команди відсортовані за алфавітом, які за весь час зіграли всього 1 гру");
}

public class FootballGame
{
    public DateTime Date { get; set; }
    public string Home_team { get; set; }
    public string Away_team { get; set; }
    public int Home_score { get; set; }
    public int Away_score { get; set; }
    public string Tournament { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public bool Neutral { get; set; }
}
