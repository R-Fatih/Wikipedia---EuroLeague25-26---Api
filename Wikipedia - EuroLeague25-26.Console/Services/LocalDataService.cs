using System.Text.Json;
using MiniExcelLibs;
using Wikipedia___EuroLeague25_26.Shared.Entities;

namespace Wikipedia___EuroLeague25_26.Console.Services
{
    public class LocalDataService : ILocalDataService
    {
        private readonly string _teamsPath;
        private readonly string _venuesPath;

        public LocalDataService(string teamsPath, string venuesPath)
        {
            _teamsPath = GetAbsolutePath(teamsPath);
            _venuesPath = GetAbsolutePath(venuesPath);
        }

        private static string GetAbsolutePath(string relativeOrAbsolutePath)
        {
            if (Path.IsPathRooted(relativeOrAbsolutePath))
                return relativeOrAbsolutePath;

            var baseDir = AppContext.BaseDirectory;
            return Path.Combine(baseDir, relativeOrAbsolutePath);
        }

        public async Task<List<WikiTeam>> GetTeamsAsync()
        {
            if (!File.Exists(_teamsPath))
            {
                System.Console.WriteLine($"[Uyarı] Takım dosyası bulunamadı: {_teamsPath}");
                return new List<WikiTeam>();
            }

            try
            {
                var ext = Path.GetExtension(_teamsPath).ToLowerInvariant();
                if (ext == ".xlsx")
                {
                    var teams = MiniExcel.Query<WikiTeam>(_teamsPath).ToList();
                    return teams ?? new List<WikiTeam>();
                }
                else
                {
                    var jsonText = await File.ReadAllTextAsync(_teamsPath);
                    var teams = JsonSerializer.Deserialize<List<WikiTeam>>(jsonText, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return teams ?? new List<WikiTeam>();
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"[Hata] Takım verisi okunurken hata ({_teamsPath}): {ex.Message}");
                return new List<WikiTeam>();
            }
        }

        public async Task<List<WikiVenue>> GetVenuesAsync()
        {
            if (!File.Exists(_venuesPath))
            {
                System.Console.WriteLine($"[Uyarı] Salon dosyası bulunamadı: {_venuesPath}");
                return new List<WikiVenue>();
            }

            try
            {
                var ext = Path.GetExtension(_venuesPath).ToLowerInvariant();
                if (ext == ".xlsx")
                {
                    var venues = MiniExcel.Query<WikiVenue>(_venuesPath).ToList();
                    return venues ?? new List<WikiVenue>();
                }
                else
                {
                    var jsonText = await File.ReadAllTextAsync(_venuesPath);
                    var venues = JsonSerializer.Deserialize<List<WikiVenue>>(jsonText, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return venues ?? new List<WikiVenue>();
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"[Hata] Salon verisi okunurken hata ({_venuesPath}): {ex.Message}");
                return new List<WikiVenue>();
            }
        }
    }
}
