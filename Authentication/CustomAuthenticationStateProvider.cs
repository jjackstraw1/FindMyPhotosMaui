using System.Security.Claims;
using FindMyPhotosMaui.Model;
using FindMyPhotosMaui.Services;
using Microsoft.AspNetCore.Components.Authorization;

namespace FindMyPhotosMaui.Authentication
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        public readonly AuthenticationService _authenticationService;
        private readonly ClaimsPrincipal _anonymous = new(new ClaimsIdentity());
        private readonly SecureStorageService sss = new SecureStorageService();
        
        public CustomAuthenticationStateProvider()
        {
            _authenticationService = new AuthenticationService(sss);
        }
        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var authenticationstate = new AuthenticationState(_anonymous);

            var userSession = await _authenticationService.GetUserSession();
            if (userSession is not null)
            {
                var claimsPrincipal = GetClaimsPrincipal(userSession);
                authenticationstate = new AuthenticationState(claimsPrincipal);
            }
            return authenticationstate;
        }

        public async Task UpdateAuthenticationState(UserSession? userSession, bool rememberUser = false)
        {
            ClaimsPrincipal claimsPrincipal = _anonymous;

            if (userSession is not null)
            {
                if (rememberUser)
                    await _authenticationService.SaveUserSession(userSession);
                claimsPrincipal = GetClaimsPrincipal(userSession);
            }
            else
            {
                _authenticationService.RemoveUserSession();
            }
            }

       // NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(ClaimsPrincipal)));
        

        private ClaimsPrincipal GetClaimsPrincipal(UserSession userSession)
        {
            return new ClaimsPrincipal(new ClaimsIdentity(
            [
                new(ClaimTypes.Name, userSession.UserName!),
                new(ClaimTypes.Role, userSession.Role!)
            ], "CustomAuth"));
        }
    }
}
