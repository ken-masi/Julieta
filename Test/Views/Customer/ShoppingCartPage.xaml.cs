namespace Test;

public partial class ShoppingCartPage : ContentPage
{
	private int _quantity = 1;
	private decimal _pricePerItem = 480.00m;

	public ShoppingCartPage()
	{
		InitializeComponent();
		UpdateTotals();
	}

	private async void OnBackClicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	private void OnDecreaseQuantityClicked(object sender, EventArgs e)
	{
		if (_quantity > 1)
		{
			_quantity--;
			UpdateQuantityDisplay();
			UpdateTotals();
		}
	}

	private void OnIncreaseQuantityClicked(object sender, EventArgs e)
	{
		_quantity++;
		UpdateQuantityDisplay();
		UpdateTotals();
	}

	private void UpdateQuantityDisplay()
	{
		QuantityLabel.Text = _quantity.ToString();
	}

	private void UpdateTotals()
	{
		decimal subtotal = _pricePerItem * _quantity;

		// Update labels
		SubtotalLabel.Text = $"?{subtotal:F2}";
		TotalLabel.Text = $"?{subtotal:F2}";
		ItemCountLabel.Text = $"{_quantity} item(s)";
	}

	private async void OnDeleteItemClicked(object sender, EventArgs e)
	{
		bool answer = await DisplayAlert(
			"Remove Item",
			"Are you sure you want to remove this item from cart?",
			"Yes",
			"No");

		if (answer)
		{
			await DisplayAlert("Removed", "Item removed from cart", "OK");
			// TODO: Actually remove from cart and go back or show empty cart
			await Navigation.PopAsync();
		}
	}

	private async void OnCheckoutClicked(object sender, EventArgs e)
	{
		// Calculate total
		decimal total = _pricePerItem * _quantity;

		await Navigation.PushAsync(new CheckoutPage());

		// TODO: Navigate to checkout page or create order
		// await Navigation.PushAsync(new CheckoutPage(total, _quantity));
	}
}