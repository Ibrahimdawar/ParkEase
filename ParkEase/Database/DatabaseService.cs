using SQLite;
using ParkEase.Models;

namespace ParkEase.Database
{
	public class DatabaseService
	{
		private SQLiteAsyncConnection _database;

		public DatabaseService()
		{
			string dbPath = Path.Combine(
				FileSystem.AppDataDirectory,
				"parkease.db"
			);
			_database = new SQLiteAsyncConnection(dbPath);

			_database.CreateTableAsync<User>().Wait();
			_database.CreateTableAsync<ParkingSlot>().Wait();
			_database.CreateTableAsync<Vehicle>().Wait();
			_database.CreateTableAsync<Payment>().Wait();
		}

		// User methods
		public Task<User> GetUserAsync(string username, string password) =>
			_database.Table<User>()
				.Where(u => u.Username == username && u.Password == password)
				.FirstOrDefaultAsync();

		public Task<int> SaveUserAsync(User user) =>
			_database.InsertAsync(user);

		// Slot methods
		public Task<List<ParkingSlot>> GetSlotsAsync() =>
			_database.Table<ParkingSlot>().ToListAsync();

		public Task<int> SaveSlotAsync(ParkingSlot slot) =>
			_database.InsertAsync(slot);

		public Task<int> UpdateSlotAsync(ParkingSlot slot) =>
			_database.UpdateAsync(slot);

		public Task<int> DeleteSlotAsync(ParkingSlot slot) =>
			_database.DeleteAsync(slot);

		// Vehicle methods
		public Task<List<Vehicle>> GetVehiclesAsync() =>
			_database.Table<Vehicle>().ToListAsync();

		public Task<int> SaveVehicleAsync(Vehicle vehicle) =>
			_database.InsertAsync(vehicle);

		public Task<int> UpdateVehicleAsync(Vehicle vehicle) =>
			_database.UpdateAsync(vehicle);

		// Payment methods
		public Task<List<Payment>> GetPaymentsAsync() =>
			_database.Table<Payment>().ToListAsync();

		public Task<int> SavePaymentAsync(Payment payment) =>
			_database.InsertAsync(payment);
	}
}