namespace Test;

public partial class PurchaseCompletedPage : ContentPage
{
	public PurchaseCompletedPage()
	{
		InitializeComponent();
	}

	private async void OnBackClicked(object sender, EventArgs e)
	{
		// Go back to home page
		await Navigation.PopToRootAsync();
	}

	private async void OnProductsClicked(object sender, EventArgs e)
	{
		// Navigate to Products page
		await Navigation.PushAsync(new ProductsPage());
	}

	private async void OnMyOrdersClicked(object sender, EventArgs e)
	{
		// Navigate to View Order Page
		await Navigation.PushAsync(new ViewOrderPage());
	}
}