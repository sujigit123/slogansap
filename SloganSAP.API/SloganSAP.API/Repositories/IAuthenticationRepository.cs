using SloganSAP.API.Models;

namespace SloganSAP.API.Repositories
{
    public interface IAuthenticationnRepository
    {
        Task<bool> IsValidUser(Credential credential);
    }
}
