namespace SloganSAP.API.Services
{
    public interface ITokenService
    {
        string GetToken(string userName, string role);
    }
}
