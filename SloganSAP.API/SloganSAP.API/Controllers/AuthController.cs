using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SloganSAP.API.Models;
using SloganSAP.API.Services;

namespace SloganSAP.API.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        public readonly IAuthenticationnService _authenticationService;
        public readonly ITokenService _tokenService;
        public AuthController(ITokenService tokenService, IAuthenticationnService authenticationService)
        {
            _tokenService = tokenService;
            _authenticationService = authenticationService;
        }

        [HttpPost]
        public async Task<string> Authenticate([FromBody] Credential credential)
        {
            bool isValidUser = await _authenticationService.IsValidUser(credential);
            if (isValidUser)
            {
                return _tokenService.GetToken(credential.userName, "Admin");
            }
            return ("Invalid User");
        }
    }
}
