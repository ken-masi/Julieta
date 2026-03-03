namespace Test;

public partial class SettingsPage : ContentPage
{
	private bool _isEditMode = false;

	public SettingsPage()
	{
		InitializeComponent();
	}

	private async void OnBackClicked(object sender, EventArgs e)
	{
		// If in edit mode, ask for confirmation
		if (_isEditMode)
		{
			bool answer = await DisplayAlert(
				"Unsaved Changes",
				"You have unsaved changes. Are you sure you want to go back?",
				"Yes",
				"No");

			if (!answer)
				return;
		}
		
		await Navigation.PopAsync();
	}

	private void OnEditClicked(object sender, EventArgs e)
	{
		// Toggle edit mode
		_isEditMode = true;

		// Show edit fields, hide display labels
		FullNameDisplay.IsVisible = false;
		FullNameEditFrame.IsVisible = true;

		StoreNameDisplay.IsVisible = false;
		StoreNameEditFrame.IsVisible = true;

		BarangayDisplay.IsVisible = false;
		BarangayEditFrame.IsVisible = true;

		AddressDisplay.IsVisible = false;
		AddressEditFrame.IsVisible = true;

		PhoneDisplay.IsVisible = false;
		PhoneEditFrame.IsVisible = true;

		// Show action buttons
		EditButtonsContainer.IsVisible = true;

		// Hide Edit button in header
		EditButton.IsVisible = false;
	}

	private void OnCancelClicked(object sender, EventArgs e)
	{
		// Reset to original values
		FullNameEntry.Text = FullNameDisplay.Text;
		StoreNameEntry.Text = StoreNameDisplay.Text;
		BarangayEntry.Text = BarangayDisplay.Text;
		AddressEditor.Text = AddressDisplay.Text;
		PhoneEntry.Text = PhoneDisplay.Text;

		// Exit edit mode
		ExitEditMode();
	}

	private async void OnSaveChangesClicked(object sender, EventArgs e)
	{
		// Validate inputs
		if (string.IsNullOrWhiteSpace(FullNameEntry.Text))
		{
			await DisplayAlert("Validation Error", "Please enter your full name", "OK");
			return;
		}

		if (string.IsNullOrWhiteSpace(PhoneEntry.Text))
		{
			await DisplayAlert("Validation Error", "Please enter your phone number", "OK");
			return;
		}

		// Update display labels with new values
		FullNameDisplay.Text = FullNameEntry.Text;
		UserNameLabel.Text = FullNameEntry.Text;

		StoreNameDisplay.Text = StoreNameEntry.Text;
		StoreNameDisplayLabel.Text = StoreNameEntry.Text;

		BarangayDisplay.Text = BarangayEntry.Text;
		AddressDisplay.Text = AddressEditor.Text;
		PhoneDisplay.Text = PhoneEntry.Text;

		// TODO: Save to database
		// var user = new User
		// {
		//     FullName = FullNameEntry.Text,
		//     StoreName = StoreNameEntry.Text,
		//     Barangay = BarangayEntry.Text,
		//     Address = AddressEditor.Text,
		//     PhoneNumber = PhoneEntry.Text
		// };
		// await _database.UpdateUserAsync(user);

		// Show success message
		await DisplayAlert("Success", "Your information has been updated successfully!", "OK");

		// Exit edit mode
		ExitEditMode();
	}

	private void ExitEditMode()
	{
		_isEditMode = false;

		// Hide edit fields, show display labels
		FullNameDisplay.IsVisible = true;
		FullNameEditFrame.IsVisible = false;

		StoreNameDisplay.IsVisible = true;
		StoreNameEditFrame.IsVisible = false;

		BarangayDisplay.IsVisible = true;
		BarangayEditFrame.IsVisible = false;

		AddressDisplay.IsVisible = true;
		AddressEditFrame.IsVisible = false;

		PhoneDisplay.IsVisible = true;
		PhoneEditFrame.IsVisible = false;

		// Hide action buttons
		EditButtonsContainer.IsVisible = false;

		// Show Edit button in header
		EditButton.IsVisible = true;
	}
}