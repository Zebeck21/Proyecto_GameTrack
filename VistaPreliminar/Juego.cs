using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace VistaPreliminar
{
    class Juego
    {

        public string Id { get; set; } = "";

        [JsonPropertyName("titulo")]
        public string Titulo { get; set; } = "";

        [JsonPropertyName("desarrollador")]
        public string Desarrollador { get; set; } = "";

        [JsonPropertyName("descripcion")]
        public string Descripcion { get; set; } = "";

        [JsonPropertyName("genero")]
        public string Genero { get; set; } = "";

        [JsonPropertyName("plataforma")]
        public string Plataforma { get; set; } = "";

        [JsonPropertyName("anio")]
        public int Anio { get; set; }

        [JsonPropertyName("caratulaUrl")]
        public string CaratulaUrl { get; set; } = "";

        [JsonPropertyName("destacado")]
        public bool Destacado { get; set; }

        [JsonPropertyName("numVotos")]
        public int NumVotos { get; set; }

        [JsonPropertyName("sumaPuntos")]
        public int SumaPuntos { get; set; }


    }
}
