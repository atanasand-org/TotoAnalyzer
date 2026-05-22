using TotoAnalyzer.Models;

namespace TotoAnalyzer.Services
{
    public class Statistics
    {
        private readonly IEnumerable<DrawResult> _draws;

        public Statistics(IEnumerable<DrawResult> draws)
        {
            _draws = draws;
        }

        // =========================
        // TOP NUMBERS
        // =========================

        public Dictionary<int, int> TopNumbers(int n)
        {
            return _draws
                .SelectMany(x => x.Numbers)
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .Take(n)
                .ToDictionary(
                    g => g.Key,
                    g => g.Count());
        }

        // =========================
        // HOT PAIRS
        // =========================

        public List<(int, int, int)> GetHotPairs(int top)
        {
            var pairs =
                _draws
                    .SelectMany(draw =>
                    {
                        List<(int, int)> drawPairs = new();

                        for (int i = 0; i < draw.Numbers.Count; i++)
                        {
                            for (int j = i + 1; j < draw.Numbers.Count; j++)
                            {
                                int a = draw.Numbers[i];
                                int b = draw.Numbers[j];

                                if (a > b)
                                {
                                    (a, b) = (b, a);
                                }

                                drawPairs.Add((a, b));
                            }
                        }

                        return drawPairs;
                    })
                    .GroupBy(x => x)
                    .Select(g =>
                        (
                            g.Key.Item1,
                            g.Key.Item2,
                            g.Count()
                        ))
                    .OrderByDescending(x => x.Item3)
                    .Take(top)
                    .ToList();

            return pairs;
        }

        // =========================
        // DISTRIBUTION BY TENS
        // =========================

        public Dictionary<string, int> GetDistribution()
        {
            return _draws
                .SelectMany(x => x.Numbers)
                .GroupBy(x =>
                {
                    if (x <= 10)
                        return "1-10";

                    if (x <= 20)
                        return "11-20";

                    if (x <= 30)
                        return "21-30";

                    if (x <= 40)
                        return "31-40";

                    return "41-49";
                })
                .ToDictionary(
                    g => g.Key,
                    g => g.Count());
        }
    }
}