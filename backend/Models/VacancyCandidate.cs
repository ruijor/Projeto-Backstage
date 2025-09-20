namespace backend.Models
{
    public class VacancyCandidate
    {
        public int VacancyId { get; set; }
        public int UserId { get; set; }
        public bool Approved { get; set; }
    }
}

