namespace Test;

public partial class ViewOrderPage : ContentPage
{
	public ViewOrderPage()
	{
		InitializeComponent();
	}

	private async void OnBackClicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	private async void OnViewDetailsClicked(object sender, EventArgs e)
	{
		var button = sender as Button;
		var orderId = button?.CommandParameter as string;

		if (!string.IsNullOrEmpty(orderId))
		{
			await DisplayAlert("Order Details", $"Viewing details for {orderId}", "OK");
			// TODO: Navigate to Order Details page
			// await Navigation.PushAsync(new OrderDetailsPage(orderId));
			await Navigation.PushAsync(new OrderDetailsPage(orderId));
		}
	}
}