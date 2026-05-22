using TotoAnalyzer.Services;

Console.OutputEncoding =
    System.Text.Encoding.UTF8;

Console.WriteLine(
    "============================================");

Console.WriteLine(
    "            ТОТО АНАЛИЗАТОР");

Console.WriteLine(
    "============================================");

DataLoader loader = new();

var allDraws =
    (await loader.LoadAllDataAsync())
    .ToList();

Console.WriteLine();
Console.WriteLine(
    $"Тиражи: {allDraws.Count}");

Console.WriteLine();
Console.WriteLine(
    "ТЕСТ НА ГОДИНИ:");

foreach (var draw in allDraws.Take(10))
{
    Console.WriteLine(
        $"{draw.Year} => " +
        $"{string.Join(" ", draw.Numbers)}");
}

int fromYear = 1958;
int toYear = 2025;

while (true)
{
    var filteredDraws =
        allDraws
            .Where(x =>
                x.Year >= fromYear &&
                x.Year <= toYear)
            .ToList();

    Statistics statistics =
        new(filteredDraws);

    Visualizer visualizer =
        new();

    Console.WriteLine();
    Console.WriteLine(
        "============================================");

    Console.WriteLine(
        $"ПЕРИОД: {fromYear} - {toYear}");

    Console.WriteLine(
        $"Тиражи в периода: {filteredDraws.Count}");

    Console.WriteLine(
        "============================================");

    Console.WriteLine(
        "[1] Избери период");

    Console.WriteLine(
        "[2] Топ N най-чести числа");

    Console.WriteLine(
        "[3] Горещи двойки");

    Console.WriteLine(
        "[4] Разпределение по десетици");

    Console.WriteLine(
        "[5] Heat Map");

    Console.WriteLine(
        "[0] Изход");

    Console.WriteLine(
        "============================================");

    Console.Write("Избор: ");

    string? choice =
        Console.ReadLine();

    Console.WriteLine();

    switch (choice)
    {
        // =========================
        // PERIOD
        // =========================

        case "1":

            Console.Write(
                "От година: ");

            bool validFrom =
                int.TryParse(
                    Console.ReadLine(),
                    out int newFrom);

            Console.Write(
                "До година: ");

            bool validTo =
                int.TryParse(
                    Console.ReadLine(),
                    out int newTo);

            if (validFrom &&
                validTo &&
                newFrom <= newTo)
            {
                fromYear = newFrom;
                toYear = newTo;

                Console.WriteLine(
                    "Периодът е зададен.");
            }
            else
            {
                Console.WriteLine(
                    "Невалиден период.");
            }

            break;

        // =========================
        // TOP NUMBERS
        // =========================

        case "2":

            Console.Write(
                "Колко числа: ");

            if (int.TryParse(
                    Console.ReadLine(),
                    out int topN))
            {
                var top =
                    statistics.TopNumbers(topN);

                Console.WriteLine();
                Console.WriteLine(
                    $"ТОП {topN} ЧИСЛА");

                visualizer.DrawBarChart(top);
            }
            else
            {
                Console.WriteLine(
                    "Невалидно число.");
            }

            break;

        // =========================
        // HOT PAIRS
        // =========================

        case "3":

            Console.Write(
                "Колко двойки: ");

            if (int.TryParse(
                    Console.ReadLine(),
                    out int pairsCount))
            {
                var hotPairs =
                    statistics.GetHotPairs(
                        pairsCount);

                Console.WriteLine();
                Console.WriteLine(
                    "ГОРЕЩИ ДВОЙКИ");

                foreach (var pair in hotPairs)
                {
                    Console.WriteLine(
                        $"{pair.Item1} - " +
                        $"{pair.Item2} => " +
                        $"{pair.Item3}");
                }
            }
            else
            {
                Console.WriteLine(
                    "Невалидно число.");
            }

            break;

        // =========================
        // DISTRIBUTION
        // =========================

        case "4":

            var distribution =
                statistics.GetDistribution();

            Console.WriteLine();
            Console.WriteLine(
                "РАЗПРЕДЕЛЕНИЕ ПО ДЕСЕТИЦИ");

            foreach (var item in distribution)
            {
                Console.WriteLine(
                    $"{item.Key} => {item.Value}");
            }

            break;

        // =========================
        // HEAT MAP
        // =========================

        case "5":

            Console.WriteLine();
            Console.WriteLine(
                "HEAT MAP");

            var all =
                statistics.TopNumbers(49);

            visualizer.DrawHeatMap(all);

            Console.WriteLine();

            break;

        // =========================
        // EXIT
        // =========================

        case "0":

            Console.WriteLine(
                "Изход...");

            return;

        // =========================
        // INVALID
        // =========================

        default:

            Console.WriteLine(
                "Невалиден избор.");

            break;
    }

    Console.WriteLine();
    Console.WriteLine(
        "Натисни клавиш...");

    Console.ReadKey();

    Console.Clear();
}