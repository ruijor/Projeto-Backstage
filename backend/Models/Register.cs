namespace backend.Models
{
    public class Register
    {
        public LocationPostPut Location { get; set; }
        public UserPostPut User { get; set; }
        public List<SkillPostPut> Skills { get; set; }
    }
}