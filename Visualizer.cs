namespace TotoAnalyzer.Services
{
    public class Visualizer
    {
        public void DrawBarChart(Dictionary<int, int> data)
        {
            if (data.Count == 0)
            {
                Console.WriteLine("Няма данни.");
                return;
            }

            int max = data.Values.Max();

            foreach (var item in data)
            {
                int size =
                    (int)((item.Value / (double)max) * 40);

                Console.WriteLine(
                    $"{item.Key,2} | {new string('#', size)} {item.Value}");
            }
        }

        public void DrawHeatMap(Dictionary<int, int> frequencies)
        {
            var ordered = frequencies
                .OrderByDescending(x => x.Value)
                .ToList();

            int total = ordered.Count;

            int hot = (int)(total * 0.3);

            int neutral = (int)(total * 0.7);

            for (int i = 1; i <= 49; i++)
            {
                int index = ordered.FindIndex(x => x.Key == i);

                if (index < hot)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
                else if (index < neutral)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                }

                Console.Write($"{i,2} ");

                Console.ResetColor();

                if (i % 7 == 0)
                {
                    Console.WriteLine();
                }
            }
        }
    }
}