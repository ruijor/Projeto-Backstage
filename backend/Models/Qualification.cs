namespace backend.Models
{
    public class Qualification
    {
        public int Id { get; set; }
        public int SkillId { get; set; }
        public string Company { get; set; } = string.Empty;
    }
}
