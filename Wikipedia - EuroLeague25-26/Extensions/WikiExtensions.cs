using Wikipedia___EuroLeague25_26.Entities;
using Wikipedia___EuroLeague25_26.Services;

namespace Wikipedia___EuroLeague25_26.Extensions
{
    public  class WikiExtensions
    {
        private readonly IGitService _gitService;

        public WikiExtensions(IGitService gitService)
        {
            _gitService = gitService;
        }
        public async Task<WikiMatch> Transform(WikiMatch match)
        {
            var teams = await _gitService.GetTeams();
            var venues = await _gitService.GetVenues();
            var homeTeam = teams.FirstOrDefault(t => t.code == match.HomeTeamAbbr);
            var awayTeam = teams.FirstOrDefault(t => t.code == match.AwayTeamAbbr);
            var venue = venues.FirstOrDefault(v => v.name == match.Venue);
            if (homeTeam != null)
            {
                match.HomeTeamFull = homeTeam.wikiName;
                match.HomeTeamAbbr = homeTeam.wikiShort;
                match.HomeTeamCountry=homeTeam.countryCode;
            }
            if (awayTeam != null)
            {
                match.AwayTeamFull = awayTeam.wikiName;
                match.AwayTeamAbbr = awayTeam.wikiShort;
                match.AwayTeamCountry=awayTeam.countryCode;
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
