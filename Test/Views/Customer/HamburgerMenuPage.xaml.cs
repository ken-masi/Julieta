namespace Test;

public partial class HamburgerMenuPage : ContentPage
{
	public HamburgerMenuPage()
	{
		InitializeComponent();

		// Fire-and-forget - animation runs in background
		_ = AnimateMenuIn();
	}

	private async Task AnimateMenuIn()
	{
		// Slide menu from left (-280) to visible (0)
		await MenuFrame.TranslateTo(0, 0, 250, Easing.CubicOut);
	}

	private async Task AnimateMenuOut()
	{
		// Slide menu back to left (-280)
		await MenuFrame.TranslateTo(-280, 0, 200, Easing.CubicIn);
	}

	private async void OnCloseClicked(object sender, EventArgs e)
	{
		await AnimateMenuOut();
		await Navigation.PopModalAsync();
	}

	private async void OnOverlayTapped(object sender, EventArgs e)
	{
		// Close menu when user taps outside
		await AnimateMenuOut();
		await Navigation.PopModalAsync();
	}

	private async void OnTransactionHistoryClicked(object sender, EventArgs e)
	{
		try
		{
			await AnimateMenuOut();
			await Navigation.PopModalAsync();

			// Alternative method
			var mainPage = Application.Current.MainPage as NavigationPage;
			if (mainPage != null)
			{
				await mainPage.PushAsync(new TransactionHistoryPage());
			}
			else
			{
				await DisplayAlert("Error", "NavigationPage not found!", "OK");
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", $"Navigation error: {ex.Message}", "OK");
		}
	}

	private async void OnReturnOrderClicked(object sender, EventArgs e)
	{
		try
		{
			await AnimateMenuOut();
			await Navigation.PopModalAsync();

			// Alternative method
			var mainPage = Application.Current.MainPage as NavigationPage;
			if (mainPage != null)
			{
				await mainPage.PushAsync(new ReturnOrderPage());
			}
			else
			{
				await DisplayAlert("Error", "NavigationPage not found!", "OK");
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", $"Navigation error: {ex.Message}", "OK");
		}
	}

	private async void OnSettingsClicked(object sender, EventArgs e)
	{
		try
		{
			await AnimateMenuOut();
			await Navigation.PopModalAsync();

			// Alternative method
			var mainPage = Application.Current.MainPage as NavigationPage;
			if (mainPage != null)
			{
				await mainPage.PushAsync(new SettingsPage());
			}
			else
			{
				await DisplayAlert("Error", "NavigationPage not found!", "OK");
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", $"Navigation error: {ex.Message}", "OK");
		}
	}

	private async void OnLogoutClicked(object sender, EventArgs e)
	{
		// Show confirmation
		bool answer = await Application.Current.MainPage.DisplayAlert(
			"Logout",
			"Are you sure you want to logout?",
			"Yes",
			"No");

		if (answer)
		{
			// ONE LINE - Replace entire app with login page!
			Application.Current.MainPage = new NavigationPage(new LogInPage());
		}
	}
}
		
	// If user clicked "No", do nothing


