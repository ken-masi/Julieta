namespace Test;

public partial class CheckoutPage : ContentPage
{
	private bool _isCashOnDelivery = true; // Default payment method
	private string _selectedImagePath = "";

	public CheckoutPage()
	{
		InitializeComponent();
	}

	private async void OnBackClicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	private void OnCashOnDeliveryClicked(object sender, EventArgs e)
	{
		// Select Cash on Delivery
		_isCashOnDelivery = true;

		// Update radio buttons
		CodRadioInner.IsVisible = true;
		GCashRadioInner.IsVisible = false;

		// Update border colors
		CodRadioButton.BorderColor = Color.FromArgb("#00C853");
		GCashRadioButton.BorderColor = Color.FromArgb("#E0E0E0");

		// Hide GCash details section
		GCashDetailsSection.IsVisible = false;
	}

	private void OnGCashClicked(object sender, EventArgs e)
	{
		// Select GCash
		_isCashOnDelivery = false;

		// Update radio buttons
		CodRadioInner.IsVisible = false;
		GCashRadioInner.IsVisible = true;

		// Update border colors
		CodRadioButton.BorderColor = Color.FromArgb("#E0E0E0");
		GCashRadioButton.BorderColor = Color.FromArgb("#00C853");

		// Show GCash details section
		GCashDetailsSection.IsVisible = true;
	}

	private async void OnUploadImageClicked(object sender, EventArgs e)
	{
		try
		{
			var result = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions
			{
				Title = "Select Payment Proof"
			});

			if (result != null)
			{
				_selectedImagePath = result.FullPath;
				SelectedImageLabel.Text = $"✓ Selected: {result.FileName}";
				SelectedImageLabel.IsVisible = true;

				await DisplayAlert("Success", "Payment proof uploaded successfully!", "OK");
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", $"Unable to pick image: {ex.Message}", "OK");
		}
	}

	private async void OnPlaceOrderClicked(object sender, EventArgs e)
	{
		// Validate based on payment method
		if (_isCashOnDelivery)
		{
			// Cash on Delivery - No validation needed, proceed directly
			await PlaceOrder();
		}
		else
		{
			// GCash - Validate reference number and image
			if (string.IsNullOrWhiteSpace(ReferenceNumberEntry.Text))
			{
				await DisplayAlert("Validation Error", "Please enter your GCash reference number", "OK");
				return;
			}

			if (string.IsNullOrEmpty(_selectedImagePath))
			{
				await DisplayAlert("Validation Error", "Please upload your payment proof", "OK");
				return;
			}

			// All validations passed, proceed
			await PlaceOrder();
		}
	}

	private async Task PlaceOrder()
	{
		string paymentMethod = _isCashOnDelivery ? "Cash on Delivery" : "GCash";

		// TODO: Save order to database
		// var order = new Order
		// {
		//     PaymentMethod = paymentMethod,
		//     Total = 960.00m,
		//     Status = "Pending",
		//     ReferenceNumber = _isCashOnDelivery ? "" : ReferenceNumberEntry.Text,
		//     PaymentProofPath = _selectedImagePath,
		//     OrderDate = DateTime.Now
		// };
		// await _database.SaveOrderAsync(order);

		// Navigate to Purchase Completed page
		await Navigation.PushAsync(new PurchaseCompletedPage());
	}
}