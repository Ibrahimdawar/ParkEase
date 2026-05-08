using ParkEase.Database;
using ParkEase.Models;

namespace ParkEase.Pages
{
	public partial class HistoryPage : ContentPage
	{
		private readonly DatabaseService _database;
		private List<Vehicle> _allVehicles = new();
		private List<Payment> _allPayments = new();
		private bool _isVehiclesTab = true;

		public HistoryPage(DatabaseService database)
		{
			InitializeComponent();
			_database = database;
		}

		protected override async void OnAppearing()
		{
			base.OnAppearing();
			await LoadData();
		}

		private async Task LoadData()
		{
			_allVehicles = await _database.GetVehiclesAsync();
			_allPayments = await _database.GetPaymentsAsync();
			ApplyFilter(SearchEntry.Text ?? "");
		}

		private void ApplyFilter(string query)
		{
			query = query.Trim().ToLower();

			if (_isVehiclesTab)
			{
				var filtered = string.IsNullOrEmpty(query)
					? _allVehicles
					: _allVehicles.Where(v =>
						v.VehicleNo.ToLower().Contains(query) ||
						v.Owner.ToLower().Contains(query))
					.ToList();

				VehiclesCollection.ItemsSource = filtered;
				ResultsLabel.Text = $"{filtered.Count} vehicle(s) found";
			}
			else
			{
				var filtered = string.IsNullOrEmpty(query)
					? _allPayments
					: _allPayments.Where(p =>
						p.VehicleNo.ToLower().Contains(query))
					.ToList();

				PaymentsCollection.ItemsSource = filtered;
				ResultsLabel.Text = $"{filtered.Count} payment(s) found";
			}
		}

		private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
		{
			ApplyFilter(e.NewTextValue ?? "");
		}

		private async void OnVehiclesTabClicked(object sender, EventArgs e)
		{
			_isVehiclesTab = true;

			// Show vehicles
			VehiclesCollection.IsVisible = true;
			PaymentsCollection.IsVisible = false;

			// Update tab styles
			VehiclesTab.BackgroundColor = Color.FromArgb("#3B82F6");
			PaymentsTab.BackgroundColor = Color.FromArgb("#1E293B");

			// Update tab label colors
			var vehiclesLabel = (Label)((Border)VehiclesTab).Content;
			vehiclesLabel.TextColor = Colors.White;

			var paymentsLabel = (Label)((Border)PaymentsTab).Content;
			paymentsLabel.TextColor = Color.FromArgb("#64748B");

			ApplyFilter(SearchEntry.Text ?? "");
		}

		private async void OnPaymentsTabClicked(object sender, EventArgs e)
		{
			_isVehiclesTab = false;

			// Show payments
			VehiclesCollection.IsVisible = false;
			PaymentsCollection.IsVisible = true;

			// Update tab styles
			PaymentsTab.BackgroundColor = Color.FromArgb("#3B82F6");
			VehiclesTab.BackgroundColor = Color.FromArgb("#1E293B");

			// Update tab label colors
			var paymentsLabel = (Label)((Border)PaymentsTab).Content;
			paymentsLabel.TextColor = Colors.White;

			var vehiclesLabel = (Label)((Border)VehiclesTab).Content;
			vehiclesLabel.TextColor = Color.FromArgb("#64748B");

			ApplyFilter(SearchEntry.Text ?? "");
		}

		private async void OnBackClicked(object sender, EventArgs e)
		{
			await Shell.Current.GoToAsync("//DashboardPage");
		}
	}
}