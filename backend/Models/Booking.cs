using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
	public class Booking
	{
		[Key]
		public int Id { get; set; }

		[Required]
		public int EntityId { get; set; }

		[Required]
		public string EntityType { get; set; } = string.Empty;

		[Required]
		public int ClientId { get; set; }

		[Required]
		public string ClientType { get; set; } = string.Empty;

		[Required]
		public DateTime StartDate { get; set; }

		[Required]
		public DateTime EndDate { get; set; }

		public bool Canceled { get; set; } = false;

	}
}