using ParkEase.Database;
using ParkEase.Models;

namespace ParkEase.Pages
{
	public partial class VehicleExitPage : ContentPage
	{
		private readonly DatabaseService _database;
		private Vehicle _currentVehicle;
		private decimal _totalFee;

		public VehicleExitPage(DatabaseService database)
		{
			InitializeComponent();
			_database = database;
		}

		private async void OnSearchClicked(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(SearchEntry.Text))
			{
				await DisplayAlert("Error",
					"Please enter vehicle number!", "OK");
				return;
			}

			// Search vehicle
			var vehicles = await _database.GetVehiclesAsync();
			_currentVehicle = vehicles
				.Where(v => v.VehicleNo == SearchEntry.Text
					&& v.ExitTime == DateTime.MinValue)
				.FirstOrDefault();

			if (_currentVehicle == null)
			{
				await DisplayAlert("Not Found",
					"Vehicle not found or already exited!", "OK");
				DetailsCard.IsVisible = false;
				return;
			}

			// Calculate fee
			var hours = (DateTime.Now - _currentVehicle.EntryTime).TotalHours;
			_totalFee = (decimal)Math.Ceiling(hours) * 100; // 100 PKR per hour

			// Show details
			VehicleNoLabel.Text = _currentVehicle.VehicleNo;
			OwnerLabel.Text = _currentVehicle.Owner;
			EntryTimeLabel.Text = _currentVehicle
				.EntryTime.ToString("dd/MM/yyyy hh:mm tt");
			FeeLabel.Text = $"PKR {_totalFee}";

			DetailsCard.IsVisible = true;
		}

		private async void OnExitClicked(object sender, EventArgs e)
		{
			// Update vehicle exit time
			_currentVehicle.ExitTime = DateTime.Now;
			await _database.UpdateVehicleAsync(_currentVehicle);

			// Free the slot
			var slots = await _database.GetSlotsAsync();
			var slot = slots.FirstOrDefault(s =>
				s.SlotId.ToString() == _currentVehicle.SlotId);
			if (slot != null)
			{
				slot.Status = "Free";
				await _database.UpdateSlotAsync(slot);
			}

			// Save payment
			var payment = new Payment
			{
				VehicleNo = _currentVehicle.VehicleNo,
				Amount = _totalFee,
				PaymentDate = DateTime.Now
			};
			await _database.SavePaymentAsync(payment);

			// Hide details card
			DetailsCard.IsVisible = false;
			SearchEntry.Text = string.Empty;

			await DisplayAlert("Success",
				$"Vehicle exited! Total fee: PKR {_totalFee}", "OK");
		}

		private async void OnBackClicked(object sender, EventArgs e)
		{
			await Shell.Current.GoToAsync("//DashboardPage");
		}
	}
}