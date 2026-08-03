using Wikipedia___EuroLeague25_26.Services;
using Wikipedia___EuroLeague25_26.Shared.Entities;

namespace Wikipedia___EuroLeague25_26.Extensions
{
    public class WikiExtensions
    {
        private readonly IGitService _gitService;
        List<WikiTeam> wikiTeams;
        List<WikiVenue> wikiVenues;

        public WikiExtensions(IGitService gitService)
        {
            _gitService = gitService;
            wikiTeams = _gitService.GetTeams().Result;
            wikiVenues = _gitService.GetVenues().Result;
        }

        public async Task<WikiMatch> Transform(WikiMatch match)
        {
            var teams = wikiTeams;
            var venues = wikiVenues;
            var homeTeam = teams.FirstOrDefault(t => t.code == match.HomeTeamAbbr);
            var awayTeam = teams.FirstOrDefault(t => t.code == match.AwayTeamAbbr);
            var venue = venues.FirstOrDefault(v => v.name == match.Venue);
            if (homeTeam != null)
            {
                match.HomeTeamFull = homeTeam.wikiName;
                match.HomeTeamAbbr = homeTeam.wikiShort;
                match.HomeTeamCountry = homeTeam.countryCode;
            }
            if (awayTeam != null)
            {
                match.AwayTeamFull = awayTeam.wikiName;
                match.AwayTeamAbbr = awayTeam.wikiShort;
                match.AwayTeamCountry = awayTeam.countryCode;
            }
            if (venue != null)
            {
                match.Venue = venue.wikiName;
                match.City = venue.city;
                match.Country = venue.country;
            }
            return match;
        }
    }
}
