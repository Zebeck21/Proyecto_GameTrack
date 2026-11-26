using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace VistaPreliminar
{
    class FirebaseService
    {

        // Dirección de Firebase Realtime Database
        private const string FirebaseUrl =
            "https://gametrack-38554-default-rtdb.europe-west1.firebasedatabase.app/";

        // Cliente HTTP para realizar las peticiones
        private static readonly HttpClient httpClient =
            new HttpClient();

        // Id recibido desde el Login
        private readonly string _idToken;

        // Constructor
        public FirebaseService(string idToken)
        {
            _idToken = idToken;
        }

        // Método para consultar la ruta de Firebase GameTrack
        public async Task<string> ObtenerDatos(string ruta)
        {
            string url = FirebaseUrl
                + ruta
                + ".json?auth="
                + Uri.EscapeDataString(_idToken);

            HttpResponseMessage respuesta =
                await httpClient.GetAsync(url);

            respuesta.EnsureSuccessStatusCode();

            string contenido =
                await respuesta.Content.ReadAsStringAsync();

            return contenido;
        }
    
    }
}
