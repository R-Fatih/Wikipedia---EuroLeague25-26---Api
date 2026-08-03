using Wikipedia___EuroLeague25_26.Shared.Entities;
using Wikipedia___EuroLeague25_26.Shared.Shared;

namespace Wikipedia___EuroLeague25_26.Services
{
    public class GitService : IGitService
    {
        private readonly HttpClient _httpClient;

        public GitService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<WikiTeam>> GetTeams()
        {
            return await _httpClient.GetFromJsonAsync<List<WikiTeam>>(Constants.GitUrls.Teams) ?? new List<WikiTeam>();
        }

        public async Task<List<WikiVenue>> GetVenues()
        {
            return await _httpClient.GetFromJsonAsync<List<WikiVenue>>(Constants.GitUrls.Venues) ?? new List<WikiVenue>();
        }
    }
}
