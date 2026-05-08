using SQLite;

namespace ParkEase.Models
{
	public class Vehicle
	{
		[PrimaryKey, AutoIncrement]
		public int Id { get; set; }
		public string VehicleNo { get; set; }
		public string Owner { get; set; }
		public DateTime EntryTime { get; set; }
		public DateTime ExitTime { get; set; }
		public string SlotId { get; set; }
	}
}