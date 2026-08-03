using Wikipedia___EuroLeague25_26.Shared.Entities;

namespace Wikipedia___EuroLeague25_26.Services
{
    public interface IGitService
    {
        Task<List<WikiTeam>> GetTeams();
        Task<List<WikiVenue>> GetVenues();
    }
}
