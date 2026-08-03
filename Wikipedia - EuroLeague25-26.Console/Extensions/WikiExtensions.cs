using Wikipedia___EuroLeague25_26.Console.Services;
using Wikipedia___EuroLeague25_26.Shared.Entities;

namespace Wikipedia___EuroLeague25_26.Console.Extensions
{
    public class WikiExtensions
    {
        private List<WikiTeam>? _wikiTeams;
        private List<WikiVenue>? _wikiVenues;

        public HashSet<string> UnmatchedTeams { get; } = new(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> UnmatchedVenues { get; } = new(StringComparer.OrdinalIgnoreCase);

        public async Task InitializeAsync(ILocalDataService localDataService)
        {
            _wikiTeams = await localDataService.GetTeamsAsync();
            _wikiVenues = await localDataService.GetVenuesAsync();
        }

        public WikiMatch Transform(WikiMatch match, string langCode = "TR")
        {
            var teams = _wikiTeams ?? new List<WikiTeam>();
            var venues = _wikiVenues ?? new List<WikiVenue>();

            bool isEnglish = langCode.Equals("EN", StringComparison.OrdinalIgnoreCase);

            var homeTeam = teams.FirstOrDefault(t => string.Equals(t.code, match.HomeTeamAbbr, StringComparison.OrdinalIgnoreCase));
            var awayTeam = teams.FirstOrDefault(t => string.Equals(t.code, match.AwayTeamAbbr, StringComparison.OrdinalIgnoreCase));
            var venue = venues.FirstOrDefault(v => string.Equals(v.name, match.Venue, StringComparison.OrdinalIgnoreCase));

            if (homeTeam != null)
            {
                match.HomeTeamFull = (isEnglish && !string.IsNullOrWhiteSpace(homeTeam.wikiNameEN))
                    ? homeTeam.wikiNameEN
                    : homeTeam.wikiName;
                match.HomeTeamAbbr = homeTeam.wikiShort;
                match.HomeTeamCountry = homeTeam.countryCode;
            }
            else if (!string.IsNullOrWhiteSpace(match.HomeTeamAbbr))
            {
                UnmatchedTeams.Add($"{match.HomeTeamAbbr} ({match.HomeTeamFull})");
            }

            if (awayTeam != null)
            {
                match.AwayTeamFull = (isEnglish && !string.IsNullOrWhiteSpace(awayTeam.wikiNameEN))
                    ? awayTeam.wikiNameEN
                    : awayTeam.wikiName;
                match.AwayTeamAbbr = awayTeam.wikiShort;
                match.AwayTeamCountry = awayTeam.countryCode;
            }
            else if (!string.IsNullOrWhiteSpace(match.AwayTeamAbbr))
            {
                UnmatchedTeams.Add($"{match.AwayTeamAbbr} ({match.AwayTeamFull})");
            }

            if (venue != null)
            {
                match.Venue = (isEnglish && !string.IsNullOrWhiteSpace(venue.wikiNameEN))
                    ? venue.wikiNameEN
                    : venue.wikiName;
                match.City = venue.city;
                match.Country = venue.country;
            }
            else if (!string.IsNullOrWhiteSpace(match.Venue) &&
                     !match.Venue.Equals("To Be Confirmed", StringComparison.OrdinalIgnoreCase) &&
                     !match.Venue.Equals("[[To Be Confirmed]]", StringComparison.OrdinalIgnoreCase))
            {
                UnmatchedVenues.Add(match.Venue);
            }

            return match;
        }
    }
}
