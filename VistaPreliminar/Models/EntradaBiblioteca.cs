using System.Text.Json.Serialization;

namespace VistaPreliminar.Models
{
    // Un juego dentro de la biblioteca del usuario: /usuarios/{uid}/biblioteca/{juegoId}
    public class EntradaBiblioteca
    {
        // La clave del nodo (el id del juego: g001, g002...). No va dentro del JSON.
        [JsonIgnore]
        public string JuegoId { get; set; } = "";

        // "pendiente", "en curso" o "completado"
        [JsonPropertyName("estado")]
        public string Estado { get; set; } = "";

        // Nota de 1 a 10 (opcional)
        [JsonPropertyName("puntuacion")]
        public double? Puntuacion { get; set; }

        [JsonPropertyName("horasTotales")]
        public double HorasTotales { get; set; }

        // Formato dd-mm-aaaa
        [JsonPropertyName("fechaAnadido")]
        public string FechaAnadido { get; set; } = "";
    }
}
