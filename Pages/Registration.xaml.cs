namespace FindMyPhotosMaui.Pages;

public partial class Registration : ContentPage
{
	public Registration()
	{
		InitializeComponent();
	}

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        // Add registration logic here...
        await DisplayAlert("Register", "Account created successfully!", "OK");
        await Shell.Current.GoToAsync("//LoginPage");
    }

}