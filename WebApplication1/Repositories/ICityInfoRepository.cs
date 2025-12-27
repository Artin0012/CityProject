using WebApplication1.Entities;
using WebApplication1.Identity;

namespace WebApplication1.Repositories
{
    public interface ICityInfoRepository
    {
        //city
        Task<IEnumerable<City>> GetCitiseAsync();
        Task<City?> GetCityeAsync(int cityId, bool includePointsOfInterest);
        Task<bool>CityExistsAsync(int cityId);

        //poinofinterest
        Task<IEnumerable<PointsOfInterest>> GetPointsOfInterestsAsync(int cityId);
        Task<PointsOfInterest?> GetPointOfInterestsAsync(int cityId, int pointOfInterestId);
        Task AddPointOfInterestForCityAsync(int cityId,PointsOfInterest pointOfInterest);
        void DeletePointOfInterest(PointsOfInterest pointsOfInterest);

        // Authentication
        //Task<IEnumerable<UserIdentity>> GetAuthenticationsAsync();
        //Task<UserIdentity?> GetAuthenticationByIdAsync(int id);
        //Task<UserIdentity?> GetAuthenticationByUsernameAsync(string userName);
        //Task AddAuthenticationAsync(UserIdentity user);
        //void DeleteAuthentication(UserIdentity user);

        // Save 
        Task<bool> SaveChangesAsync();
    }
}
    

