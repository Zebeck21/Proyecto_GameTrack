using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VistaPreliminar.Models;

namespace VistaPreliminar.Services
{
    // Acceso a la biblioteca del usuario que ha iniciado sesión
    public class BibliotecaService
    {
        // Obtener todos los juegos de la biblioteca del usuario actual
        public async Task<List<EntradaBiblioteca>> ObtenerBiblioteca()
        {
            string ruta = "usuarios/" + Session.Uid + "/biblioteca";

            var datos = await FirebaseService
                .GetAsync<Dictionary<string, EntradaBiblioteca>>(ruta);

            List<EntradaBiblioteca> lista = new List<EntradaBiblioteca>();

            if (datos != null)
            {
                foreach (var elemento in datos)
                {
                    if (elemento.Value != null)
                    {
                        elemento.Value.JuegoId = elemento.Key;
                        lista.Add(elemento.Value);
                    }
                }
            }

            return lista;
        }

        // Biblioteca del usuario unida con los datos de cada juego (título), ordenada por título
        public async Task<List<ItemBiblioteca>> ObtenerItemsBiblioteca()
        {
            List<EntradaBiblioteca> entradas = await ObtenerBiblioteca();
            List<Juego> juegos = await new JuegoService().ObtenerTodosLosJuegos();

            // Se relaciona cada entrada con su juego mediante el id (referencia por identificador)
            Dictionary<string, Juego> juegosPorId = juegos.ToDictionary(j => j.Id);

            return entradas
                .Select(e => new ItemBiblioteca
                {
                    JuegoId = e.JuegoId,
                    Titulo = juegosPorId.TryGetValue(e.JuegoId, out Juego? juego)
                        ? juego.Titulo
                        : e.JuegoId,
                    Estado = e.Estado,
                    HorasTotales = e.HorasTotales,
                    Puntuacion = e.Puntuacion
                })
                .OrderBy(i => i.Titulo)
                .ToList();
        }
    }
}
