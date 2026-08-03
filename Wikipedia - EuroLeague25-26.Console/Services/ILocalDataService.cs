using Wikipedia___EuroLeague25_26.Shared.Entities;

namespace Wikipedia___EuroLeague25_26.Console.Services
{
    public interface ILocalDataService
    {
        Task<List<WikiTeam>> GetTeamsAsync();
        Task<List<WikiVenue>> GetVenuesAsync();
    }
}
