namespace FindMyPhotosMaui.Model
{
    public class UserSession(string userName, string role)
    {
        public string? UserName { get; set; } = userName;
        public string? Role { get; set; } = role;
    }
}
