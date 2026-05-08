using ParkEase.Database;

namespace ParkEase.Pages
{
	public partial class DashboardPage : ContentPage
	{
		private readonly DatabaseService _database;

		public DashboardPage(DatabaseService database)
		{
			InitializeComponent();
			_database = database;
		}

		protected override async void OnAppearing()
		{
			base.OnAppearing();
			await LoadStats();
		}

		private async Task LoadStats()
		{
			var slots = await _database.GetSlotsAsync();
			var vehicles = await _database.GetVehiclesAsync();
			var payments = await _database.GetPaymentsAsync();

			TotalSlotsLabel.Text = slots.Count.ToString();

			AvailableSlotsLabel.Text = slots
				.Count(s => s.Status == "Free").ToString();

			TotalVehiclesLabel.Text = slots
				.Count(s => s.Status == "Occupied").ToString();

			var todayRevenue = payments
				.Where(p => p.PaymentDate.Date == DateTime.Today)
				.Sum(p => p.Amount);
			RevenueLabel.Text = todayRevenue.ToString("N0");

			if (vehicles.Any())
			{
				var last = vehicles.Last();
				RecentActivitiesLabel.Text =
					$"🚘 {last.VehicleNo} — {last.Owner}\n" +
					$"📅 Entry: {last.EntryTime:dd/MM/yyyy hh:mm tt}";
			}
			else
			{
				RecentActivitiesLabel.Text = "No recent activities found";
			}
		}

		private async void OnVehiclesClicked(object sender, EventArgs e) =>
			await Shell.Current.GoToAsync("//VehicleEntryPage");

		private async void OnSlotsClicked(object sender, EventArgs e) =>
			await Shell.Current.GoToAsync("//SlotsPage");

		private async void OnVehicleExitClicked(object sender, EventArgs e) =>
			await Shell.Current.GoToAsync("//VehicleExitPage");

		private async void OnFeeClicked(object sender, EventArgs e) =>
			await Shell.Current.GoToAsync("//FeeCalculatorPage");

		private async void OnHistoryClicked(object sender, EventArgs e) =>
			await Shell.Current.GoToAsync("//HistoryPage");

		private async void OnLogoutClicked(object sender, EventArgs e)
		{
			bool confirm = await DisplayAlert(
				"Logout",
				"Are you sure you want to logout?",
				"Yes", "No");
			if (confirm)
				await Shell.Current.GoToAsync("//LoginPage");
		}
	}
}