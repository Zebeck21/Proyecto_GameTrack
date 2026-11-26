using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;

namespace VistaPreliminar
{
    class JuegoService
    {

        private readonly FirebaseService _firebaseService;

        public JuegoService(FirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        // Obtener todos los videojuegos
        public async Task<List<Juego>> ObtenerTodosLosJuegos()
        {
            string json = await _firebaseService.ObtenerDatos("juegos");

            var datos = JsonSerializer.Deserialize<Dictionary<string, Juego>>(json);

            List<Juego> juegos = new List<Juego>();

            if (datos != null)
            {
                foreach (var elemento in datos)
                {
                    if (elemento.Value != null)
                    {
                        elemento.Value.Id = elemento.Key;
                        juegos.Add(elemento.Value);
                    }
                }
            }

            return juegos;
        }

        // Obtener solamente los videojuegos destacados
        public async Task<List<Juego>> ObtenerJuegosDestacados()
        {
            List<Juego> juegos = await ObtenerTodosLosJuegos();

            foreach (var juego in juegos)
            {
                MessageBox.Show(
                    $"Título: {juego.Titulo}\n" +
                    $"Destacado: {juego.Destacado}"
                );
            }

            return juegos.FindAll(j => j.Destacado);
        }

    }
}
