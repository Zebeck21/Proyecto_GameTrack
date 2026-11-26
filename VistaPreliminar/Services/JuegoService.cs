using System.Collections.Generic;
using System.Threading.Tasks;
using VistaPreliminar.Models;

namespace VistaPreliminar.Services
{
    // Acceso a los datos de los videojuegos (usa FirebaseService para hablar con Firebase)
    public class JuegoService
    {
        // Obtener todos los videojuegos del catálogo
        public async Task<List<Juego>> ObtenerTodosLosJuegos()
        {
            var datos = await FirebaseService.GetAsync<Dictionary<string, Juego>>("juegos");

            List<Juego> juegos = new List<Juego>();

            if (datos != null)
            {
                foreach (var elemento in datos)
                {
                    if (elemento.Value != null)
                    {
                        elemento.Value.Id = elemento.Key;   // la clave (g001, g002...) pasa a ser el Id

                        // Se comprueba que el nombre guardado en Firebase coincide con un archivo
                        // de la carpeta Imagenes-Covers; si coincide, se guarda la ruta de la imagen.
                        elemento.Value.CaratulaRuta =
                            CaratulaService.ObtenerRuta(elemento.Value.CaratulaUrl);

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

            return juegos.FindAll(j => j.Destacado);
        }
    }
}
