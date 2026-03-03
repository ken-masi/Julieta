namespace Test;

public partial class ReturnOrderPage : ContentPage
{
	public ReturnOrderPage()
	{
		InitializeComponent();
	}

	private async void OnBackClicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	private async void OnSubmitClicked(object sender, EventArgs e)
	{
		// Validate all required fields
		if (string.IsNullOrWhiteSpace(ProductNameEntry.Text))
		{
			await DisplayAlert("Validation Error", "Please enter the product name", "OK");
			return;
		}

		if (string.IsNullOrWhiteSpace(BrandEntry.Text))
		{
			await DisplayAlert("Validation Error", "Please enter the brand name", "OK");
			return;
		}

		if (string.IsNullOrWhiteSpace(QuantityEntry.Text) || !int.TryParse(QuantityEntry.Text, out int quantity) || quantity <= 0)
		{
			await DisplayAlert("Validation Error", "Please enter a valid quantity (must be greater than 0)", "OK");
			return;
		}

		if (string.IsNullOrWhiteSpace(ReasonEditor.Text))
		{
			await DisplayAlert("Validation Error", "Please provide a reason for return", "OK");
			return;
		}

		// All validations passed - Submit return request
		await SubmitReturnRequest();
	}

	private async Task SubmitReturnRequest()
	{
		// Show loading indicator (optional)
		// ActivityIndicator.IsRunning = true;

		// TODO: Save return request to database
		// var returnRequest = new ReturnRequest
		// {
		//     ProductName = ProductNameEntry.Text,
		//     Brand = BrandEntry.Text,
		//     Quantity = int.Parse(QuantityEntry.Text),
		//     Reason = ReasonEditor.Text,
		//     Notes = NotesEditor.Text,
		//     RequestDate = DateTime.Now,
		//     Status = "Pending"
		// };
		// await _database.SaveReturnRequestAsync(returnRequest);

		// Show success message
		await DisplayAlert(
			"Request Submitted",
			$"Your return request has been submitted successfully!\n\n" +
			$"Product: {ProductNameEntry.Text}\n" +
			$"Quantity: {QuantityEntry.Text}\n\n" +
			$"We'll review your request within 24-48 hours and contact you via your registered contact number.",
			"OK");

		// Clear form
		ClearForm();

		// Go back to previous page or home
		await Navigation.PopAsync();
	}

	private void ClearForm()
	{
		ProductNameEntry.Text = string.Empty;
		BrandEntry.Text = string.Empty;
		QuantityEntry.Text = "1";
		ReasonEditor.Text = string.Empty;
		NotesEditor.Text = string.Empty;
	}
}