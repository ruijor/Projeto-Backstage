using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
	public class BookingPostPut
	{

        [Required]
		public int EntityId { get; set; }

		[Required]
		public int ClientId { get; set; }
	
		[Required]
		public string EntityType { get; set; } = string.Empty;

		[Required]
		public string ClientType { get; set; } = string.Empty;

		[Required]
		public DateTime StartDate { get; set; }

		[Required]
		public DateTime EndDate { get; set; }

		public bool Canceled { get; set; } = false;
	}
}