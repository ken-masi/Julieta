namespace Test;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
	}

	// Top Menu Button - Show Hamburger Menu
	private async void OnMenuClicked(object sender, EventArgs e)
	{
		await Navigation.PushModalAsync(new HamburgerMenuPage());
	}

	// Menu Cards Navigation
	private async void OnHomeClicked(object sender, EventArgs e)
	{
		await DisplayAlert("Home", "You are already on the Home page", "OK");
	}

	private async void OnProductsClicked(object sender, EventArgs e)
	{
		// Navigate to Products Page
		await Navigation.PushAsync(new ProductsPage());
	}

	private async void OnFAQsClicked(object sender, EventArgs e)
	{
		// Navigate to FAQs Page
		await Navigation.PushAsync(new FAQsPage());
	}

	private async void OnContactsClicked(object sender, EventArgs e)
	{
		// Navigate to Contact Us Page
		await Navigation.PushAsync(new ContactUsPage());
	}

	private async void OnAboutUsClicked(object sender, EventArgs e)
	{
		// Navigate to About Us Page
		await Navigation.PushAsync(new AboutUsPage());
	}

	private async void OnViewOrdersClicked(object sender, EventArgs e)
	{
		// Navigate to My Orders Page
		await Navigation.PushAsync(new ViewOrderPage());
	}

}