using System.Text.Json;
using FindMyPhotosMaui.Interface;
using FindMyPhotosMaui.Model;
using FindMyPhotosMaui.Services;
using Microsoft.Maui.Storage;


namespace FindMyPhotosMaui.Authentication
{
    public class AuthenticationService(ISecureStorageService sss)
    {
        private const string USER_SESSION_KEY = "app_user_session";
        public async Task<UserSession> GetUserSession()
        {
            UserSession? userSession = null;

            //            var userSessionJson = await SecureStorage.Default.GetAsync(USER_SESSION_KEY);
            //SecureStorageService sss = new();
            var userSessionJson = await sss.Get(USER_SESSION_KEY);
            if (!string.IsNullOrEmpty(userSessionJson))
                userSession = JsonSerializer.Deserialize<UserSession>(userSessionJson);
            return userSession;
        }

        public async Task SaveUserSession(UserSession userSession)
        {

            var userSessionJson = JsonSerializer.Serialize(userSession);
            await sss.Save(USER_SESSION_KEY, userSessionJson);
        }

        public bool RemoveUserSession()
        {
            return SecureStorage.Remove(USER_SESSION_KEY);
        }
    }
}
