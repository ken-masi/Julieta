namespace Test.Controls;

public partial class BottomNavigationBar : ContentView
{
	public BottomNavigationBar()
	{
		InitializeComponent();
	}

	// Bottom Navigation Bar Event Handlers
	private async void OnBottomHomeClicked(object sender, EventArgs e)
	{
		// Check if already on HomePage to prevent duplicate navigation
		var currentPage = GetCurrentPage();
		if (currentPage is HomePage)
			return;

		// Navigate to Home Page
		var navigation = Application.Current.MainPage.Navigation;

		// Remove all pages and go to HomePage (clean navigation)
		await navigation.PopToRootAsync();
	}

	private async void OnBottomProductsClicked(object sender, EventArgs e)
	{
		// Check if already on ProductsPage
		var currentPage = GetCurrentPage();
		if (currentPage is ProductsPage)
			return;

		// Navigate to Products Page
		var navigation = Application.Current.MainPage.Navigation;
		await navigation.PushAsync(new ProductsPage());
	}

	private async void OnBottomOrdersClicked(object sender, EventArgs e)
	{
		// Check if already on MyOrdersPage
		var currentPage = GetCurrentPage();
		if (currentPage is ViewOrderPage)
			return;

		// Navigate to My Orders Page
		var navigation = Application.Current.MainPage.Navigation;
		await navigation.PushAsync(new ViewOrderPage());
	}

	private async void OnBottomAccountClicked(object sender, EventArgs e)
	{
		// Check if already on SettingsPage
		var currentPage = GetCurrentPage();
		if (currentPage is SettingsPage)
			return;

		// Navigate to Settings/Account Page
		var navigation = Application.Current.MainPage.Navigation;
		await navigation.PushAsync(new SettingsPage());
	}

	// Helper method to get current page
	private Page GetCurrentPage()
	{
		var navigation = Application.Current.MainPage.Navigation;
		return navigation.NavigationStack.LastOrDefault();
	}
}