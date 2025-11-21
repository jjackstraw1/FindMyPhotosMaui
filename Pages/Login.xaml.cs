namespace FindMyPhotosMaui.Pages;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Add authentication logic here...
        await DisplayAlert("Login", "Login successful!", "OK");
        // Navigate to main app page
        await Shell.Current.GoToAsync("//HomePage");
    }

    //private async void OnLoginClicked(object sender, EventArgs e)
    //{
    //    string email = EmailEntry.Text;
    //    string password = PasswordEntry.Text;

    //    try
    //    {
    //        // Call your Identity service to authenticate
    //        // This might involve using MSAL.NET or a custom HTTP client
    //        // Example with a hypothetical AuthService:
    //       // bool success = await AuthService.LoginAsync(email, password);
    //        bool success = true;
    //        if (success)
    //        {
    //            // Store token securely (e.g., SecureStorage.SetAsync("jwt_token", token))
    //            await Shell.Current.GoToAsync("//MainPage"); // Navigate to main content
    //        }
    //        else
    //        {
    //            await DisplayAlert("Login Failed", "Invalid credentials.", "OK");
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
    //    }
    //}


}