using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace VistaPreliminar.Services
{

    public class SesionCaducadaException : Exception
    {
        public SesionCaducadaException()
            : base("La sesión ha caducado. Inicia sesión de nuevo.") { }
    }

    public static class FirebaseService
    {
        private static readonly HttpClient _http = new HttpClient();

        private const string MensajeSinConexion =
            "No se pudo conectar con el servidor. Revisa tu conexión a internet.";


        public static async Task<T?> GetAsync<T>(string ruta)
        {
            string texto = await EnviarAsync(HttpMethod.Get, ruta, null);

            if (string.IsNullOrWhiteSpace(texto) || texto == "null")
                return default;

            return JsonSerializer.Deserialize<T>(texto);
        }

        public static async Task<string> PostAsync(string ruta, object datos)
        {
            string texto = await EnviarAsync(HttpMethod.Post, ruta, datos);

            using JsonDocument doc = JsonDocument.Parse(texto);
            return doc.RootElement.GetProperty("name").GetString() ?? "";
        }

        public static async Task PatchAsync(string ruta, object datos)
        {
            await EnviarAsync(HttpMethod.Patch, ruta, datos);
        }


        public static async Task DeleteAsync(string ruta)
        {
            await EnviarAsync(HttpMethod.Delete, ruta, null);
        }


        private static async Task<string> EnviarAsync(HttpMethod metodo, string ruta, object? cuerpo)
        {
            if (Session.HaCaducado)
            {
                if (!await AuthService.RenovarAsync())
                    throw new SesionCaducadaException();
            }

            HttpResponseMessage respuesta = await EnviarUnaVezAsync(metodo, ruta, cuerpo);

            if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
            {

                if (!await AuthService.RenovarAsync())
                    throw new SesionCaducadaException();

                respuesta = await EnviarUnaVezAsync(metodo, ruta, cuerpo);

                if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
                    throw new Exception("Acceso denegado: las reglas de seguridad no permiten esta operación.");
            }

            string texto = await respuesta.Content.ReadAsStringAsync();

            if (!respuesta.IsSuccessStatusCode)
                throw new Exception("Error de Firebase (" + (int)respuesta.StatusCode + "): " + texto);

            return texto;
        }

        private static async Task<HttpResponseMessage> EnviarUnaVezAsync(
            HttpMethod metodo, string ruta, object? cuerpo)
        {
            string url = Config.DatabaseUrl + "/" + ruta + ".json?auth="
                         + Uri.EscapeDataString(Session.IdToken);

            HttpRequestMessage peticion = new HttpRequestMessage(metodo, url);

            if (cuerpo != null)
                peticion.Content = JsonContent.Create(cuerpo);

            try
            {
                return await _http.SendAsync(peticion);
            }
            catch (HttpRequestException)
            {
                throw new Exception(MensajeSinConexion);
            }
        }
    }
}
