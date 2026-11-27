namespace VistaPreliminar.Models
{

    public class ItemBiblioteca
    {
        public string JuegoId { get; set; } = "";
        public string Titulo { get; set; } = "";

        public string Estado { get; set; } = "";

        public double HorasTotales { get; set; }
        public double? Puntuacion { get; set; }


        public string FechaAnadido { get; set; } = "";


        public string EstadoTexto => Estado.ToUpper();

        public string HorasTexto =>
            HorasTotales > 0
                ? HorasTotales.ToString("0.#") + " horas jugadas"
                : "Sin empezar";

        public string PuntuacionTexto =>
            Puntuacion.HasValue
                ? "★ " + Puntuacion.Value.ToString("0.#") + " / 10"
                : "";
    }
}
