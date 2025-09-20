namespace backend.Models
{
    public class Location
    {
        public int ID { get; set; }
        public string district { get; set; } = string.Empty;

        public string municipality { get; set; } = string.Empty;

        public string locality { get; set; } = string.Empty;

        public string postcode { get; set; } = string.Empty;

        public string street { get; set; } = string.Empty;

    }


}
