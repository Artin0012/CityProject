using Microsoft.AspNetCore.Identity;
using WebApplication1.Identity;

namespace WebApplication1.Repositories
{
    public class UserRepository
    {
        private readonly UserManager<UserIdentity> _userManager;

        public UserRepository(UserManager<UserIdentity> userManager)
        {
            _userManager = userManager;
        }
        public async Task<IdentityResult> CreateUserAsync(
            UserIdentity user, string password)
        {
            return await _userManager.CreateAsync(user, password);
        }

        public async Task<UserIdentity?> GetByUserNameAsync(string userName)
        {
            return await _userManager.FindByNameAsync(userName);
        }
    }
}
