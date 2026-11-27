using System.Text.Json.Serialization;

namespace VistaPreliminar.Models
{
    // Una sesión de juego: /usuarios/{uid}/sesiones/{sesionId}
    public class Sesion
    {
        // La clave del nodo (generada por Firebase al crearla con POST). No va dentro del JSON.
        [JsonIgnore]
        public string Id { get; set; } = "";

        // Referencia al juego del catálogo
        [JsonPropertyName("juegoId")]
        public string JuegoId { get; set; } = "";

        // Formato dd-mm-aaaa
        [JsonPropertyName("fecha")]
        public string Fecha { get; set; } = "";

        [JsonPropertyName("horas")]
        public double Horas { get; set; }
    }
}
