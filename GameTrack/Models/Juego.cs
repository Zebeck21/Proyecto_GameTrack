using System.Text.Json.Serialization;

namespace VistaPreliminar.Models
{
    public class Juego
    {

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

        [JsonIgnore]
        public double Media => NumVotos > 0 ? SumaPuntos / NumVotos : 0;

        [JsonIgnore]
        public string? CaratulaRuta { get; set; }
    }
}
