using SloganSAP.API.Models;

namespace SloganSAP.API.Services
{
    public interface IAuthenticationnService
    {
        Task<bool> IsValidUser(Credential credential);
    }
}
