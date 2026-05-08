using ParkEase.Database;
using ParkEase.Models;

namespace ParkEase.Pages
{
	public partial class VehicleEntryPage : ContentPage
	{
		private readonly DatabaseService _database;
		private List<ParkingSlot> _freeSlots;

		public VehicleEntryPage(DatabaseService database)
		{
			InitializeComponent();
			_database = database;
			EntryTimeLabel.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt");
		}

		protected override async void OnAppearing()
		{
			base.OnAppearing();
			await LoadFreeSlots();
		}

		private async Task LoadFreeSlots()
		{
			var slots = await _database.GetSlotsAsync();
			_freeSlots = slots.Where(s => s.Status == "Free").ToList();

			SlotPicker.ItemsSource = _freeSlots
				.Select(s => $"{s.SlotNumber} - {s.Floor}")
				.ToList();
		}

		private async void OnEntryClicked(object sender, EventArgs e)
		{
			// Validation
			if (string.IsNullOrEmpty(VehicleNoEntry.Text) ||
				string.IsNullOrEmpty(OwnerEntry.Text) ||
				SlotPicker.SelectedIndex == -1)
			{
				await DisplayAlert("Error",
					"Please fill all fields!", "OK");
				return;
			}

			// Get selected slot
			var selectedSlot = _freeSlots[SlotPicker.SelectedIndex];

			// Save vehicle
			var vehicle = new Vehicle
			{
				VehicleNo = VehicleNoEntry.Text,
				Owner = OwnerEntry.Text,
				EntryTime = DateTime.Now,
				SlotId = selectedSlot.SlotId.ToString()
			};

			await _database.SaveVehicleAsync(vehicle);

			// Update slot status to Occupied
			selectedSlot.Status = "Occupied";
			await _database.UpdateSlotAsync(selectedSlot);

			// Clear fields
			VehicleNoEntry.Text = string.Empty;
			OwnerEntry.Text = string.Empty;
			SlotPicker.SelectedIndex = -1;

			await DisplayAlert("Success",
				$"Vehicle {vehicle.VehicleNo} registered successfully!", "OK");

			// Reload slots
			await LoadFreeSlots();
		}

		private async void OnBackClicked(object sender, EventArgs e)
		{
			await Shell.Current.GoToAsync("//DashboardPage");
		}
	}
}