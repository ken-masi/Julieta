namespace Test;

public partial class ContactUsPage : ContentPage
{
	public ContactUsPage()
	{
		InitializeComponent();
	}

	private async void OnBackClicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	private async void OnPhoneClicked(object sender, EventArgs e)
	{
		try
		{
			// Opens the phone dialer with the number
			if (PhoneDialer.Default.IsSupported)
			{
				PhoneDialer.Default.Open("+63912345678");
			}
			else
			{
				await DisplayAlert("Phone", "+63 912 345 6789", "OK");
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", $"Unable to open phone dialer: {ex.Message}", "OK");
		}
	}

	private async void OnTextSMSClicked(object sender, EventArgs e)
	{
		try
		{
			// Opens SMS app with the number
			if (Sms.Default.IsComposeSupported)
			{
				var message = new SmsMessage("", new[] { "0912345678" });
				await Sms.Default.ComposeAsync(message);
			}
			else
			{
				await DisplayAlert("SMS", "0912 345 6789", "OK");
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", $"Unable to open SMS: {ex.Message}", "OK");
		}
	}

	private async void OnEmailClicked(object sender, EventArgs e)
	{
		try
		{
			// Opens email app
			if (Email.Default.IsComposeSupported)
			{
				var message = new EmailMessage
				{
					Subject = "Inquiry",
					Body = "",
					To = new List<string> { "julieta.softdrinks@email.com" }
				};
				await Email.Default.ComposeAsync(message);
			}
			else
			{
				await DisplayAlert("Email", "julieta.softdrinks@email.com", "OK");
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", $"Unable to open email: {ex.Message}", "OK");
		}
	}

	private async void OnFacebookClicked(object sender, EventArgs e)
	{
		try
		{
			// Opens Facebook page in browser
			var facebookUrl = "https://www.facebook.com/JulietaSoftDrinks";
			await Browser.Default.OpenAsync(facebookUrl, BrowserLaunchMode.SystemPreferred);
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", $"Unable to open Facebook: {ex.Message}", "OK");
		}
	}
}