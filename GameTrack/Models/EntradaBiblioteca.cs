using System.Text.Json.Serialization;

namespace VistaPreliminar.Models
{
    public class EntradaBiblioteca
    {

        [JsonIgnore]
        public string JuegoId { get; set; } = "";

        // "pendiente", "en curso" o "completado"
        [JsonPropertyName("estado")]
        public string Estado { get; set; } = "";

        // Nota de 1 a 10 
        [JsonPropertyName("puntuacion")]
        public double? Puntuacion { get; set; }

        [JsonPropertyName("horasTotales")]
        public double HorasTotales { get; set; }


        [JsonPropertyName("fechaAnadido")]
        public string FechaAnadido { get; set; } = "";
    }
}
