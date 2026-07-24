using StoreProERP.Services.Authentication;

namespace StoreProERP.Services.Interfaces;

public interface IAuthenticationService
{
    Task<LoginResult> LoginAsync(string userName, string password);
}