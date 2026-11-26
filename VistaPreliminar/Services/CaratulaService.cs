using System;
using System.IO;
using System.Linq;

namespace VistaPreliminar.Services
{
    // Busca las carátulas en la carpeta local Imagenes-Covers (junto al .exe de la aplicación)
    public static class CaratulaService
    {
        private static readonly string Carpeta =
            Path.Combine(AppContext.BaseDirectory, "Imagenes-Covers");

        // Compara el nombre guardado en Firebase (caratulaUrl) con los archivos de la carpeta.
        // Si coincide, devuelve la ruta completa de la imagen. Si no coincide, devuelve null.
        public static string? ObtenerRuta(string nombreEnFirebase)
        {
            if (string.IsNullOrWhiteSpace(nombreEnFirebase) || !Directory.Exists(Carpeta))
                return null;

            string nombre = nombreEnFirebase.Trim();

            return Directory.GetFiles(Carpeta)
                .FirstOrDefault(archivo =>
                    string.Equals(Path.GetFileName(archivo), nombre,
                                  StringComparison.OrdinalIgnoreCase));
        }
    }
}
