using System.IO.Compression;
using System.Text.RegularExpressions;
using TotoAnalyzer.Models;

namespace TotoAnalyzer.Services
{
    public class DataLoader
    {
        private readonly HttpClient _client;

        public DataLoader()
        {
            _client = new HttpClient();

            _client.DefaultRequestHeaders.Add(
                "User-Agent",
                "Mozilla/5.0");
        }

        public async Task<IEnumerable<DrawResult>> LoadAllDataAsync()
        {
            List<DrawResult> results = new();

            // =========================
            // 1958 -> 1999
            // =========================

            for (int year = 58; year <= 99; year++)
            {
                await LoadYear(
                    year.ToString(),
                    results);
            }

            // =========================
            // 2000 -> 2004
            // =========================

            for (int year = 0; year <= 4; year++)
            {
                await LoadYear(
                    year.ToString("00"),
                    results);
            }

            // =========================
            // 2005 -> 2016
            // =========================

            for (int year = 2005; year <= 2016; year++)
            {
                await LoadYear(
                    year.ToString(),
                    results);
            }

            // =========================
            // MODERN TXT LINKS
            // =========================

            Dictionary<string, string> modernTxtLinks = new()
            {
                {
                    "2018",
                    "https://info.toto.bg/content/files/2018/01/26/2a0952991d371ca5575a4d79e5c5e5d5.txt"
                },

                {
                    "2019",
                    "https://info.toto.bg/content/files/2020/01/04/149bdb98aa8426faf31b8b57fde4c5eb.txt"
                },

                {
                    "2020",
                    "https://info.toto.bg/content/files/2021/01/09/8241c0de420163c1fcfd616689d1fa33.txt"
                }
            };

            foreach (var item in modernTxtLinks)
            {
                try
                {
                    Console.WriteLine(
                        $"MODERN TXT: {item.Value}");

                    string content =
                        await _client.GetStringAsync(
                            item.Value);

                    ParseContent(
                        content,
                        results,
                        item.Key);

                    Console.WriteLine(
                        "MODERN TXT OK");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            // =========================
            // LOCAL DOCX FILES
            // =========================

            string[] localDocxFiles =
                Directory.GetFiles(
                    "/Users/atanasandreev/Downloads/data",
                    "*.docx");

            foreach (var file in localDocxFiles)
            {
                try
                {
                    Console.WriteLine(
                        $"LOCAL DOCX: {file}");

                    byte[] bytes =
                        await File.ReadAllBytesAsync(file);

                    using MemoryStream ms =
                        new(bytes);

                    using ZipArchive archive =
                        new(ms);

                    var entry =
                        archive.GetEntry(
                            "word/document.xml");

                    if (entry != null)
                    {
                        using var stream =
                            entry.Open();

                        using StreamReader reader =
                            new(stream);

                        string xml =
                            await reader.ReadToEndAsync();

                        string cleanText =
                            Regex.Replace(
                                xml,
                                "<.*?>",
                                " ");

                        string year =
                            Path.GetFileNameWithoutExtension(
                                file);

                        ParseContent(
                            cleanText,
                            results,
                            year);

                        Console.WriteLine(
                            "LOCAL DOCX OK");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            Console.WriteLine();
            Console.WriteLine(
                $"Общо тиражи: {results.Count}");

            return results;
        }

        private async Task LoadYear(
            string yearText,
            List<DrawResult> results)
        {
            string txtLink =
                $"https://info.toto.bg/content/files/stats-tiraji/649_{yearText}.txt";

            string docxLink =
                $"https://info.toto.bg/content/files/stats-tiraji/649_{yearText}.docx";

            bool loaded = false;

            // =========================
            // TXT
            // =========================

            try
            {
                Console.WriteLine(
                    $"TXT: {txtLink}");

                string content =
                    await _client.GetStringAsync(txtLink);

                ParseContent(
                    content,
                    results,
                    yearText);

                loaded = true;

                Console.WriteLine("TXT OK");
            }
            catch
            {
            }

            // =========================
            // DOCX
            // =========================

            if (!loaded)
            {
                try
                {
                    Console.WriteLine(
                        $"DOCX: {docxLink}");

                    byte[] bytes =
                        await _client.GetByteArrayAsync(docxLink);

                    using MemoryStream ms =
                        new(bytes);

                    using ZipArchive archive =
                        new(ms);

                    var entry =
                        archive.GetEntry(
                            "word/document.xml");

                    if (entry != null)
                    {
                        using var stream =
                            entry.Open();

                        using StreamReader reader =
                            new(stream);

                        string xml =
                            await reader
                                .ReadToEndAsync();

                        string cleanText =
                            Regex.Replace(
                                xml,
                                "<.*?>",
                                " ");

                        ParseContent(
                            cleanText,
                            results,
                            yearText);

                        loaded = true;

                        Console.WriteLine(
                            "DOCX OK");
                    }
                }
                catch
                {
                }
            }

            if (!loaded)
            {
                Console.WriteLine(
                    $"Няма файл за {yearText}");
            }
        }

        private void ParseContent(
            string content,
            List<DrawResult> results,
            string yearText)
        {
            var lines = content.Split(
                '\n',
                StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                try
                {
                    var numbers =
                        Regex.Matches(
                                line,
                                @"\b\d+\b")
                            .Select(x =>
                                int.Parse(x.Value))
                            .Where(x =>
                                x >= 1 &&
                                x <= 49)
                            .ToList();

                    if (numbers.Count >= 6)
                    {
                        int year;

                        if (yearText.Length == 2)
                        {
                            if (int.Parse(yearText) >= 58)
                            {
                                year =
                                    1900 +
                                    int.Parse(yearText);
                            }
                            else
                            {
                                year =
                                    2000 +
                                    int.Parse(yearText);
                            }
                        }
                        else
                        {
                            year =
                                int.Parse(yearText);
                        }

                        results.Add(new DrawResult
                        {
                            Year = year,

                            Numbers =
                                numbers
                                    .TakeLast(6)
                                    .ToList()
                        });
                    }
                }
                catch
                {
                }
            }
        }
    }
}