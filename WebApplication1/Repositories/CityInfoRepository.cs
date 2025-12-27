using Microsoft.EntityFrameworkCore;
using WebApplication1.DbContexts;
using WebApplication1.Entities;
using WebApplication1.Identity;

namespace WebApplication1.Repositories
{
    public class CityInfoRepository : ICityInfoRepository
    {
        private readonly CityInfoDbContexts _Context;

        public CityInfoRepository(CityInfoDbContexts Context)
        {
            _Context = Context ?? throw new ArgumentException(nameof(Context));
        }

        //public async Task AddAuthenticationAsync(UserIdentity user)
        //{
        //    await _Context.Users.AddAsync(user);
        //}

        public async Task AddPointOfInterestForCityAsync(int cityId, PointsOfInterest pointOfInterest)
        {
            var city = await GetCityeAsync(cityId, false);
            if (city != null)
            {
                city.PointsOfInterests.Add(pointOfInterest);
            }
        }

        public async Task<bool> CityExistsAsync(int cityId)
        {
            return await _Context.Cities.AnyAsync(c => c.Id == cityId);
        }

        //public void DeleteAuthentication(UserIdentity user)
        //{
        //    _Context.Users.Remove(user);
        //}

        public void DeletePointOfInterest(PointsOfInterest pointsOfInterest)
        {
            _Context.PointsOfInterests.Remove(pointsOfInterest);
        }

        //public async Task<UserIdentity?> GetAuthenticationByIdAsync(int id)
        //{
        //    return await _Context.Users
        //        .FirstOrDefaultAsync(u => u.Id == id);
        //}

        //public async Task<UserIdentity?> GetAuthenticationByUsernameAsync(string userName)
        //{
        //    return await _Context.Users
        //        .FirstOrDefaultAsync(u => u.UserName == userName);
        //}

        //public async Task<IEnumerable<UserIdentity>> GetAuthenticationsAsync()
        //{
        //    return await _Context.Users.ToListAsync();
        //}

        public async Task<IEnumerable<City>> GetCitiseAsync()
        {
            return await _Context.Cities
                .OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<City?> GetCityeAsync(int cityId, bool includePointsOfInterest)
        {
            if (includePointsOfInterest)
            {
                return await _Context.Cities.Include(c => c.PointsOfInterests)
                    .Where(c => c.Id == cityId)
                    .FirstOrDefaultAsync();
            }
            return await _Context.Cities
                .Where(c => c.Id == cityId)
                .FirstOrDefaultAsync();
        }

        public async Task<PointsOfInterest?> GetPointOfInterestsAsync(int cityId, int pointOfInterestId)
        {
            return await _Context.PointsOfInterests.Where(p => p.CityId == cityId && p.Id == pointOfInterestId)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<PointsOfInterest>> GetPointsOfInterestsAsync(int cityId)
        {
            return await _Context.PointsOfInterests.Where(p => p.CityId == cityId)
    .ToListAsync();
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _Context.SaveChangesAsync()) > 0;
        }
    }
}
