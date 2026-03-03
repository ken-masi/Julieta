namespace Test;

public partial class ProductsPage : ContentPage
{
	public ProductsPage()
	{
		InitializeComponent();
	}

	// Top Menu Button - Show Hamburger Menu
	private async void OnMenuClicked(object sender, EventArgs e)
	{
		await Navigation.PushModalAsync(new HamburgerMenuPage());
	}

	private async void OnCartClicked(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new ShoppingCartPage());
	}

	private async void OnCategoryClicked(object sender, EventArgs e)
	{
		// Show category filter options
		var action = await DisplayActionSheet("Select Category", "Cancel", null,
			"All Products", "Cola", "Juice", "Water", "Energy Drinks");

		if (action != "Cancel" && action != null)
		{
			await DisplayAlert("Category", $"Filtering by: {action}", "OK");
			// TODO: Filter products by category
		}
	}

	private async void OnAddToCartClicked(object sender, EventArgs e)
	{
		var button = sender as Button;
		var productName = button?.CommandParameter as string;

		if (!string.IsNullOrEmpty(productName))
		{
			await DisplayAlert("Added to Cart", $"{productName} has been added to your cart!", "OK");
			// TODO: Actually add to cart in database/memory
		}
	}
}