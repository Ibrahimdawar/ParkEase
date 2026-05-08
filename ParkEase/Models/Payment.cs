using SQLite;

namespace ParkEase.Models
{
	public class Payment
	{
		[PrimaryKey, AutoIncrement]
		public int PaymentId { get; set; }
		public string VehicleNo { get; set; }
		public decimal Amount { get; set; }
		public DateTime PaymentDate { get; set; }
	}	
}