namespace ParkEase.Pages
{
	public partial class FeeCalculatorPage : ContentPage
	{
		private const decimal HourlyRate = 100;  // PKR 100 per hour
		private const decimal DailyRate = 1000;  // PKR 1000 per day

		public FeeCalculatorPage()
		{
			InitializeComponent();
		}

		private void OnFeeTypeChanged(object sender, EventArgs e)
		{
			if (FeeTypePicker.SelectedIndex == 0)
			{
				DurationLabel.Text = "Number of Hours";
				DurationEntry.Placeholder = "Enter hours";
			}
			else
			{
				DurationLabel.Text = "Number of Days";
				DurationEntry.Placeholder = "Enter days";
			}
		}

		private void OnCalculateClicked(object sender, EventArgs e)
		{
			// Validation
			if (FeeTypePicker.SelectedIndex == -1)
			{
				DisplayAlert("Error", "Please select fee type!", "OK");
				return;
			}

			if (string.IsNullOrEmpty(DurationEntry.Text))
			{
				DisplayAlert("Error", "Please enter duration!", "OK");
				return;
			}

			if (!int.TryParse(DurationEntry.Text, out int duration)
				|| duration <= 0)
			{
				DisplayAlert("Error",
					"Please enter a valid number!", "OK");
				return;
			}

			// Calculate fee
			decimal totalFee = 0;

			if (FeeTypePicker.SelectedIndex == 0)
			{
				// Hourly
				totalFee = duration * HourlyRate;
			}
			else
			{
				// Daily
				totalFee = duration * DailyRate;
			}

			// Show result
			ResultLabel.Text = $"PKR {totalFee}";
			ResultCard.IsVisible = true;
		}

		private async void OnBackClicked(object sender, EventArgs e)
		{
			await Shell.Current.GoToAsync("//DashboardPage");
		}
	}
}