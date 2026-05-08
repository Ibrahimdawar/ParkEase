using SQLite;

namespace ParkEase.Models
{
	public class ParkingSlot
	{
		[PrimaryKey, AutoIncrement]
		public int SlotId { get; set; }
		public string SlotNumber { get; set; }
		public string Status { get; set; }
		public string Floor { get; set; }
	}
}