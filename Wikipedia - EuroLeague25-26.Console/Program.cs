using System.Net.Http.Json;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Wikipedia___EuroLeague25_26.Console.Extensions;
using Wikipedia___EuroLeague25_26.Console.Services;
using Wikipedia___EuroLeague25_26.Shared.Entities;
using Wikipedia___EuroLeague25_26.Shared.Handlers;

namespace Wikipedia___EuroLeague25_26.Console
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
            System.Console.WriteLine("================================================");
            System.Console.WriteLine("  Wikipedia Basketbol Fikstür Oluşturucu (.NET 8)");
            System.Console.WriteLine("================================================");
            System.Console.WriteLine();

            string iniPath = Path.Combine(AppContext.BaseDirectory, "settings.ini");
            if (!File.Exists(iniPath))
            {
                iniPath = "settings.ini";
            }

            var config = new IniConfigService(iniPath);

            var teamsFile = config.Get("DataFiles", "TeamsFile", "euroleagueteams.xlsx");
            var venuesFile = config.Get("DataFiles", "VenuesFile", "euroleaguevenues.xlsx");

            var localDataService = new LocalDataService(teamsFile, venuesFile);
            var wikiExtensions = new WikiExtensions();
            
            System.Console.WriteLine($"[Bilgi] Yerel Excel verileri yükleniyor ({teamsFile}, {venuesFile})...");
            await wikiExtensions.InitializeAsync(localDataService);
            System.Console.WriteLine("[Bilgi] Yerel Excel verileri başarıyla yüklendi.");
            System.Console.WriteLine();

            string leagueChoice = "";
            string langChoice = "";

            if (args.Length > 0)
            {
                leagueChoice = args[0].Trim();
                if (args.Length > 1)
                {
                    langChoice = args[1].Trim();
                }
            }

            if (string.IsNullOrWhiteSpace(leagueChoice))
            {
                System.Console.WriteLine("Lütfen çekmek istediğiniz turnuvayı seçin:");
                System.Console.WriteLine("1. EuroLeague");
                System.Console.WriteLine("2. EuroCup");
                System.Console.Write("Seçiminiz (1 veya 2) [Varsayılan: 1]: ");
                leagueChoice = System.Console.ReadLine()?.Trim() ?? "1";
                if (string.IsNullOrWhiteSpace(leagueChoice)) leagueChoice = "1";
            }

            if (string.IsNullOrWhiteSpace(langChoice))
            {
                System.Console.WriteLine();
                System.Console.WriteLine("Lütfen çıktı dilini seçin (Wikipedia Şablon Dili):");
                System.Console.WriteLine("1. Türkçe (TR)");
                System.Console.WriteLine("2. English (EN)");
                System.Console.Write("Seçiminiz (1 veya 2) [Varsayılan: 1]: ");
                langChoice = System.Console.ReadLine()?.Trim() ?? "1";
                if (string.IsNullOrWhiteSpace(langChoice)) langChoice = "1";
            }

            string compName;
            string compCode;
            string apiUrl;
            int totalWeeks;
            string outputJsonFile;
            string outputTxtFile;

            if (leagueChoice == "2" || leagueChoice.Equals("eurocup", StringComparison.OrdinalIgnoreCase))
            {
                compName = "EuroCup";
                compCode = "U";
                apiUrl = config.Get("Api", "EuroCupUrl", "https://feeds.incrowdsports.com/provider/euroleague-feeds/v2/competitions/U/seasons/U2026/games?teamCode=&phaseTypeCode=RS&roundNumber=");
                totalWeeks = config.GetInt("Api", "EuroCupTotalWeeks", 18);
                outputJsonFile = config.Get("Output", "EuroCupOutputFile", "eurocup_fixture.json");
                outputTxtFile = config.Get("Output", "EuroCupTxtFile", "eurocup_fixture.txt");
            }
            else
            {
                compName = "EuroLeague";
                compCode = "E";
                apiUrl = config.Get("Api", "EuroLeagueUrl", "https://feeds.incrowdsports.com/provider/euroleague-feeds/v2/competitions/E/seasons/E2026/games?teamCode=&phaseTypeCode=RS&roundNumber=");
                totalWeeks = config.GetInt("Api", "EuroLeagueTotalWeeks", 38);
                outputJsonFile = config.Get("Output", "EuroLeagueOutputFile", "euroleague_fixture.json");
                outputTxtFile = config.Get("Output", "EuroLeagueTxtFile", "euroleague_fixture.txt");
            }

            string langCode = (langChoice == "2" || langChoice.Equals("en", StringComparison.OrdinalIgnoreCase) || langChoice.Equals("english", StringComparison.OrdinalIgnoreCase))
                ? "EN"
                : "TR";

            System.Console.WriteLine();
            System.Console.WriteLine($">>> {compName} fikstürü çekiliyor ({langCode} Şablonu, Toplam {totalWeeks} Hafta)...");
            System.Console.WriteLine();

            var allMatches = new List<WikiMatch>();
            using var httpClient = new HttpClient();

            int totalFetchedMatches = 0;

            for (int i = 1; i <= totalWeeks; i++)
            {
                var fullUrl = $"{apiUrl}{i}";
                try
                {
                    var response = await httpClient.GetFromJsonAsync<Rootobject>(fullUrl);
                    if (response?.data != null && response.data.Length > 0)
                    {
                        int weekMatchesCount = 0;
                        foreach (var match in response.data)
                        {
                            var newMatch = new WikiMatch
                            {
                                Id = match.code,
                                MatchDate = match.date,
                                HomeTeamFull = match.home?.name ?? "",
                                AwayTeamFull = match.away?.name ?? "",
                                Round = match.round?.name ?? $"Round {i}",
                                HomeTeamAbbr = match.home?.code ?? "",
                                AwayTeamAbbr = match.away?.code ?? "",
                                Venue = match.venue?.name ?? "",
                            };

                            newMatch = wikiExtensions.Transform(newMatch, langCode);
                            newMatch.WikiBox = newMatch.CreateMatchBox(compCode, langCode);

                            allMatches.Add(newMatch);
                            weekMatchesCount++;
                        }
                        totalFetchedMatches += weekMatchesCount;
                        System.Console.WriteLine($"  ✓ Hafta {i,2}/{totalWeeks}: {weekMatchesCount} maç eklendi.");
                    }
                    else
                    {
                        System.Console.WriteLine($"  - Hafta {i,2}/{totalWeeks}: Veri bulunamadı.");
                    }
                }
                catch (Exception ex)
                {
                    System.Console.WriteLine($"  ✗ Hafta {i,2}/{totalWeeks}: Hata - {ex.Message}");
                }
            }

            System.Console.WriteLine();
            System.Console.WriteLine($"[Sonuç] Toplam {totalFetchedMatches} maç başarıyla çekildi ve dönüştürüldü.");

            // JSON Dosyasına Yaz
            var jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };

            var jsonPath = Path.Combine(Environment.CurrentDirectory, outputJsonFile);
            var jsonContent = JsonSerializer.Serialize(allMatches, jsonOptions);
            await File.WriteAllTextAsync(jsonPath, jsonContent);
            System.Console.WriteLine($"[Başarılı] Fikstür JSON dosyasına kaydedildi: {jsonPath}");

            // Wiki Şablon TXT Dosyasına Yaz
            var txtPath = Path.Combine(Environment.CurrentDirectory, outputTxtFile);
            var txtContent = string.Join("\n", allMatches.Select(m => m.WikiBox));
            await File.WriteAllTextAsync(txtPath, txtContent);
            System.Console.WriteLine($"[Başarılı] Wiki Maç Kutuları ({langCode}) TXT dosyasına kaydedildi: {txtPath}");

            // Excel/JSON'da Bulunamayan Eşleşmeyen Verilerin Uyarısını Yazdır
            if (wikiExtensions.UnmatchedTeams.Count > 0 || wikiExtensions.UnmatchedVenues.Count > 0)
            {
                System.Console.WriteLine();
                System.Console.WriteLine("=================================================");
                System.Console.WriteLine("  [UYARI] YEREL EXCEL VERİLERİNDE BULUNAMAYANLAR");
                System.Console.WriteLine("=================================================");

                if (wikiExtensions.UnmatchedTeams.Count > 0)
                {
                    System.Console.WriteLine($"\nYerel Excel'de Bulunamayan Takımlar ({wikiExtensions.UnmatchedTeams.Count} adet):");
                    foreach (var team in wikiExtensions.UnmatchedTeams)
                    {
                        System.Console.WriteLine($"  • {team}");
                    }
                }

                if (wikiExtensions.UnmatchedVenues.Count > 0)
                {
                    System.Console.WriteLine($"\nYerel Excel'de Bulunamayan Salonlar ({wikiExtensions.UnmatchedVenues.Count} adet):");
                    foreach (var venue in wikiExtensions.UnmatchedVenues)
                    {
                        System.Console.WriteLine($"  • {venue}");
                    }
                }
                System.Console.WriteLine("=================================================");
            }
            else
            {
                System.Console.WriteLine();
                System.Console.WriteLine("[Bilgi] Tüm takımlar ve salonlar yerel Excel verileri ile tam eşleşti.");
            }

            System.Console.WriteLine();
            System.Console.WriteLine("İşlem tamamlandı. Çıkmak için bir tuşa basın...");
            if (args.Length == 0 && !System.Console.IsInputRedirected)
            {
                System.Console.ReadKey();
            }
        }
    }
}
