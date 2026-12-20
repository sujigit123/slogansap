using SloganSAP.API.Models;
using SloganSAP.API.Repositories;

namespace SloganSAP.API.Services
{
    public class AuthenticationnService : IAuthenticationnService
    {
        public readonly IAuthenticationnRepository _authenticationRepository;
        public AuthenticationnService(IAuthenticationnRepository authenticationRepository)
        {
            _authenticationRepository = authenticationRepository;
        }
        public async Task<bool> IsValidUser(Credential credential)
        {
            return await _authenticationRepository.IsValidUser(credential);
        }
    }
}
