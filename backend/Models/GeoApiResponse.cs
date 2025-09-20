namespace backend.Models
{
    public class GeoApiResponse
    {
        public string CP { get; set; } = string.Empty;
        public string Distrito { get; set; } = string.Empty;
        public string Concelho { get; set; } = string.Empty;
        public string Localidade { get; set; } = string.Empty;
        public List<Partes> Partes { get; set; } = new List<Partes>();

    }

    public class Partes
    {
        public string Artéria { get; set; } = string.Empty;
    }
}
