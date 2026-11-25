using System;
using System.IO;
using System.Text.Json;

namespace VistaPreliminar.Services
{
    public static class Config
    {
        private static string? _apiKey;
        private static string? _databaseUrl;

        public static string ApiKey
        {
            get { Cargar(); return _apiKey!; }
        }

        public static string DatabaseUrl
        {
            get { Cargar(); return _databaseUrl!; }
        }

        private static void Cargar()
        {
            if (_apiKey != null) return;

            string ruta = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

            if (!File.Exists(ruta))
            {
                throw new FileNotFoundException(
                    "No se encuentra appsettings.json. Copia appsettings.example.json " +
                    "como appsettings.json y rellena tu ApiKey y DatabaseUrl.");
            }

            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(ruta));

            _apiKey = doc.RootElement.GetProperty("ApiKey").GetString() ?? "";
            _databaseUrl = (doc.RootElement.GetProperty("DatabaseUrl").GetString() ?? "").TrimEnd('/');
        }
    }
}
