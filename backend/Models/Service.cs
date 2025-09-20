namespace backend.Models
{
    public class Service
    {
        public int Id { get; set; }
        public int Owner { get; set; }
        public double Price { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
