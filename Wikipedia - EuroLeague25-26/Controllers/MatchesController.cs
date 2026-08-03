using Microsoft.AspNetCore.Mvc;
using Wikipedia___EuroLeague25_26.Extensions;
using Wikipedia___EuroLeague25_26.Shared.Entities;
using Wikipedia___EuroLeague25_26.Shared.Handlers;

namespace Wikipedia___EuroLeague25_26.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchesController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private const int totalWeek = 38;
        public List<WikiMatch> allMatches = new List<WikiMatch>();
        private readonly WikiExtensions _wikiExtensions;
        public MatchesController(IConfiguration configuration, WikiExtensions wikiExtensions)
        {
            _configuration = configuration;
            _wikiExtensions = wikiExtensions;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var url = _configuration["ApiUrl"];
            using var client = new HttpClient();

            foreach (var i in Enumerable.Range(1, totalWeek))
            {
                var response = await client.GetFromJsonAsync<Rootobject>($"{url}{i}");
                if (response?.data != null)
                {
                    foreach (var match in response.data)
                    {
                        var newMatch = new WikiMatch
                        {
                            Id = match.code,
                            MatchDate = match.date,
                            HomeTeamFull = match.home?.name ?? "",
                            AwayTeamFull = match.away?.name ?? "",
                            Round = match.round?.name ?? "",
                            AwayTeamAbbr = match.away?.code ?? "",
                            HomeTeamAbbr = match.home?.code ?? "",
                            Venue = match.venue?.name ?? "",
                        };
                        newMatch = await _wikiExtensions.Transform(newMatch);

                        allMatches.Add(newMatch);
                    }
                }
            }

            return Ok(string.Join('\n', allMatches.Select(x => x.CreateMatchBox())));
        }
    }
}
