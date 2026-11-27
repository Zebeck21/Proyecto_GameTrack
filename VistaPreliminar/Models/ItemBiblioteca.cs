namespace VistaPreliminar.Models
{
    // Lo que se muestra en "Mi biblioteca": una entrada de la biblioteca unida con los datos de su juego
    public class ItemBiblioteca
    {
        public string JuegoId { get; set; } = "";
        public string Titulo { get; set; } = "";

        // "pendiente", "en curso" o "completado" (tal cual está en Firebase)
        public string Estado { get; set; } = "";

        public double HorasTotales { get; set; }
        public double? Puntuacion { get; set; }

        // Formato dd-mm-aaaa
        public string FechaAnadido { get; set; } = "";

        // Textos ya preparados para la pantalla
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
