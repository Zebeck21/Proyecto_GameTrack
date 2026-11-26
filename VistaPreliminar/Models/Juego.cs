using System.Text.Json.Serialization;

namespace VistaPreliminar.Models
{
    public class Juego
    {
        // La clave del nodo en Firebase (g001, g002...). No va dentro del JSON del juego.
        [JsonIgnore]
        public string Id { get; set; } = "";

        [JsonPropertyName("titulo")]
        public string Titulo { get; set; } = "";

        [JsonPropertyName("genero")]
        public string Genero { get; set; } = "";

        [JsonPropertyName("plataforma")]
        public string Plataforma { get; set; } = "";

        [JsonPropertyName("anio")]
        public int Anio { get; set; }

        [JsonPropertyName("desarrollador")]
        public string Desarrollador { get; set; } = "";

        // En Firebase se guarda SOLO el nombre del archivo (por ejemplo hades-cover.jpg).
        [JsonPropertyName("caratulaUrl")]
        public string CaratulaUrl { get; set; } = "";

        [JsonPropertyName("descripcion")]
        public string Descripcion { get; set; } = "";

        [JsonPropertyName("destacado")]
        public bool Destacado { get; set; }

        [JsonPropertyName("sumaPuntos")]
        public double SumaPuntos { get; set; }

        [JsonPropertyName("numVotos")]
        public int NumVotos { get; set; }

        // Se calcula, no se guarda en Firebase.
        [JsonIgnore]
        public double Media => NumVotos > 0 ? SumaPuntos / NumVotos : 0;

        // Ruta completa del archivo en la carpeta local Imagenes-Covers.
        // La rellena JuegoService SOLO si el nombre de CaratulaUrl coincide con un archivo de la carpeta.
        // Si no coincide, queda en null y no se muestra imagen.
        [JsonIgnore]
        public string? CaratulaRuta { get; set; }
    }
}
