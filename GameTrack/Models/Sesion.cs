using System.Text.Json.Serialization;

namespace VistaPreliminar.Models
{

    public class Sesion
    {

        [JsonIgnore]
        public string Id { get; set; } = "";


        [JsonPropertyName("juegoId")]
        public string JuegoId { get; set; } = "";


        [JsonPropertyName("fecha")]
        public string Fecha { get; set; } = "";

        [JsonPropertyName("horas")]
        public double Horas { get; set; }
    }
}
