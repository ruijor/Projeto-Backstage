using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class VacancyCandidatePost
    {
        [Required]
        public int VacancyId { get; set; }

        [Required]
        public int UserId { get; set; }

        public bool Approved { get; set; }
    }
}


