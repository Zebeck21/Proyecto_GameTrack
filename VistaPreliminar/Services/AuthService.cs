using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace VistaPreliminar.Services
{
    public static class AuthService
    {
        private static readonly HttpClient _http = new HttpClient();

        private const string MensajeSinConexion =
            "No se pudo conectar con el servidor. Revisa tu conexión a internet.";

        // Inicia sesión con correo y contraseña. Si falla, lanza una Exception con un mensaje legible.
        public static async Task LoginAsync(string email, string password)
        {
            string url = "https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key="
                         + Config.ApiKey;

            var cuerpo = new { email, password, returnSecureToken = true };

            HttpResponseMessage respuesta;
            try
            {
                respuesta = await _http.PostAsJsonAsync(url, cuerpo);
            }
            catch (HttpRequestException)
            {
                throw new Exception(MensajeSinConexion);
            }

            string texto = await respuesta.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(texto);

            if (!respuesta.IsSuccessStatusCode)
                throw new Exception(TraducirError(doc));

            JsonElement r = doc.RootElement;
            Session.IdToken = r.GetProperty("idToken").GetString() ?? "";
            Session.RefreshToken = r.GetProperty("refreshToken").GetString() ?? "";
            Session.Uid = r.GetProperty("localId").GetString() ?? "";
            Session.Email = email;

            int segundos = int.Parse(r.GetProperty("expiresIn").GetString() ?? "3600");
            Session.Expira = DateTime.UtcNow.AddSeconds(segundos);
        }

        // Pide un idToken nuevo con el refreshToken. Devuelve false si hay que volver a iniciar sesión.
        public static async Task<bool> RenovarAsync()
        {
            if (string.IsNullOrEmpty(Session.RefreshToken))
                return false;

            string url = "https://securetoken.googleapis.com/v1/token?key=" + Config.ApiKey;

            var formulario = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "grant_type", "refresh_token" },
                { "refresh_token", Session.RefreshToken }
            });

            HttpResponseMessage respuesta;
            try
            {
                respuesta = await _http.PostAsync(url, formulario);
            }
            catch (HttpRequestException)
            {
                throw new Exception(MensajeSinConexion);
            }

            if (!respuesta.IsSuccessStatusCode)
            {
                Session.Limpiar();
                return false;
            }

            string texto = await respuesta.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(texto);
            JsonElement r = doc.RootElement;

            Session.IdToken = r.GetProperty("id_token").GetString() ?? "";
            Session.RefreshToken = r.GetProperty("refresh_token").GetString() ?? "";

            int segundos = int.Parse(r.GetProperty("expires_in").GetString() ?? "3600");
            Session.Expira = DateTime.UtcNow.AddSeconds(segundos);
            return true;
        }

        public static void CerrarSesion()
        {
            Session.Limpiar();
        }

        private static string TraducirError(JsonDocument doc)
        {
            string codigo = "";
            if (doc.RootElement.TryGetProperty("error", out JsonElement error)
                && error.ValueKind == JsonValueKind.Object
                && error.TryGetProperty("message", out JsonElement mensaje))
            {
                codigo = mensaje.GetString() ?? "";
            }

            if (codigo.StartsWith("INVALID_LOGIN_CREDENTIALS")
                || codigo.StartsWith("INVALID_PASSWORD")
                || codigo.StartsWith("EMAIL_NOT_FOUND"))
                return "Correo o contraseña incorrectos.";

            if (codigo.StartsWith("INVALID_EMAIL"))
                return "El correo no tiene un formato válido.";

            if (codigo.StartsWith("USER_DISABLED"))
                return "Esta cuenta está deshabilitada.";

            if (codigo.StartsWith("TOO_MANY_ATTEMPTS"))
                return "Demasiados intentos. Espera unos minutos e inténtalo de nuevo.";

            return "No se pudo iniciar sesión (" + codigo + ").";
        }
    }
}