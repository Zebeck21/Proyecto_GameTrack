using System;
using System.IO;
using System.Linq;

namespace VistaPreliminar.Services
{

    public static class CaratulaService
    {
        private static readonly string Carpeta =
            Path.Combine(AppContext.BaseDirectory, "Imagenes-Covers");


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
