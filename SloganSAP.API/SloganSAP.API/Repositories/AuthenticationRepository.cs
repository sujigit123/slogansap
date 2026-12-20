using Microsoft.EntityFrameworkCore;
using SloganSAP.API.Data;
using SloganSAP.API.Models;

namespace SloganSAP.API.Repositories
{
    public class AuthenticationRepository : IAuthenticationnRepository
    {
        public readonly SloganSAPDbContext _sloganSAPDbContext;
        public AuthenticationRepository(SloganSAPDbContext sloganSAPDbContext)
        {
            _sloganSAPDbContext = sloganSAPDbContext;
        }
        public async Task<bool> IsValidUser(Credential credential)
        {
            Users? users = await _sloganSAPDbContext.Users.FirstOrDefaultAsync(u => u.Email == credential.userName
            && u.Password == credential.password && u.Active == true);
            return users != null;
        }
    }
}
