namespace Test;

public partial class FAQsPage : ContentPage
{
	public FAQsPage()
	{
		InitializeComponent();
	}

	private async void OnBackClicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	// FAQ 1
	private void OnFAQ1Clicked(object sender, EventArgs e)
	{
		ToggleFAQ(FAQ1Answer, FAQ1Arrow);
	}

	// FAQ 2
	private void OnFAQ2Clicked(object sender, EventArgs e)
	{
		ToggleFAQ(FAQ2Answer, FAQ2Arrow);
	}

	// FAQ 3
	private void OnFAQ3Clicked(object sender, EventArgs e)
	{
		ToggleFAQ(FAQ3Answer, FAQ3Arrow);
	}

	// FAQ 4
	private void OnFAQ4Clicked(object sender, EventArgs e)
	{
		ToggleFAQ(FAQ4Answer, FAQ4Arrow);
	}

	// FAQ 5
	private void OnFAQ5Clicked(object sender, EventArgs e)
	{
		ToggleFAQ(FAQ5Answer, FAQ5Arrow);
	}

	// FAQ 6
	private void OnFAQ6Clicked(object sender, EventArgs e)
	{
		ToggleFAQ(FAQ6Answer, FAQ6Arrow);
	}

	// FAQ 7
	private void OnFAQ7Clicked(object sender, EventArgs e)
	{
		ToggleFAQ(FAQ7Answer, FAQ7Arrow);
	}

	// Toggle function to show/hide answers
	private void ToggleFAQ(VerticalStackLayout answer, Label arrow)
	{
		answer.IsVisible = !answer.IsVisible;

		// Rotate arrow
		if (answer.IsVisible)
		{
			arrow.Text = "˄"; // Arrow up
		}
		else
		{
			arrow.Text = "˅"; // Arrow down
		}
	}
}