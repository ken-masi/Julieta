namespace Test;

public partial class AboutUsPage : ContentPage
{
	public AboutUsPage()
	{
		InitializeComponent();
	}

	private async void OnBackClicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	// Bottom Navigation Bar
	private async void OnBottomHomeClicked(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new HomePage());
	}

	private async void OnBottomPhoneClicked(object sender, EventArgs e)
	{
		// Navigate to Contact Us Page
		await Navigation.PushAsync(new ContactUsPage());
	}

	private async void OnBottomCartClicked(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new ViewOrderPage());
		// When you create a Cart page, use:
		// await Navigation.PushAsync(new CartPage());
	}

	private async void OnBottomSettingsClicked(object sender, EventArgs e)
	{
		await DisplayAlert("Settings", "Settings page - Coming soon!", "OK");
		// When you create a Settings page, use:
		// await Navigation.PushAsync(new SettingsPage());
	}

	private async void OnBottomProfileClicked(object sender, EventArgs e)
	{
		await DisplayAlert("Profile", "Profile page - Coming soon!", "OK");
		// When you create a Profile page, use:
		// await Navigation.PushAsync(new ProfilePage());
	}
}