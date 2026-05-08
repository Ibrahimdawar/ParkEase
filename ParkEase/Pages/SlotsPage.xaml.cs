using ParkEase.Database;
using ParkEase.Models;

namespace ParkEase.Pages
{
	public partial class SlotsPage : ContentPage
	{
		private readonly DatabaseService _database;

		public SlotsPage(DatabaseService database)
		{
			InitializeComponent();
			_database = database;
		}

		protected override async void OnAppearing()
		{
			base.OnAppearing();
			await LoadSlots();
		}

		private async Task LoadSlots()
		{
			var slots = await _database.GetSlotsAsync();
			SlotsCollection.ItemsSource = slots;
		}

		private async void OnAddSlotClicked(object sender, EventArgs e)
		{
			// Validation
			if (string.IsNullOrEmpty(SlotNumberEntry.Text) ||
				string.IsNullOrEmpty(FloorEntry.Text))
			{
				await DisplayAlert("Error",
					"Please fill all fields!", "OK");
				return;
			}

			// Save slot
			var slot = new ParkingSlot
			{
				SlotNumber = SlotNumberEntry.Text,
				Floor = FloorEntry.Text,
				Status = "Free"
			};

			await _database.SaveSlotAsync(slot);

			// Clear fields
			SlotNumberEntry.Text = string.Empty;
			FloorEntry.Text = string.Empty;

			// Reload list
			await LoadSlots();

			await DisplayAlert("Success",
				"Slot added successfully!", "OK");
		}

		private async void OnBackClicked(object sender, EventArgs e)
		{
			await Shell.Current.GoToAsync("//DashboardPage");
		}
	}
}