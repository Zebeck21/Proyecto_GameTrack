using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VistaPreliminar.Models;

namespace VistaPreliminar.Services
{
    // Acceso a la biblioteca del usuario que ha iniciado sesión
    public class BibliotecaService
    {
        private static string RutaBiblioteca => "usuarios/" + Session.Uid + "/biblioteca";

        // Obtener todos los juegos de la biblioteca del usuario actual
        public async Task<List<EntradaBiblioteca>> ObtenerBiblioteca()
        {
            var datos = await FirebaseService
                .GetAsync<Dictionary<string, EntradaBiblioteca>>(RutaBiblioteca);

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
                    Puntuacion = e.Puntuacion,
                    FechaAnadido = e.FechaAnadido
                })
                .OrderBy(i => i.Titulo)
                .ToList();
        }

        // ¿Ese juego ya está en la biblioteca? (la clave del nodo es el id del juego)
        public async Task<bool> ExisteAsync(string juegoId)
        {
            var entrada = await FirebaseService
                .GetAsync<EntradaBiblioteca>(RutaBiblioteca + "/" + juegoId);

            return entrada != null;
        }

        // ALTA: añade un juego a la biblioteca (PATCH sobre la clave = id del juego)
        public async Task AnadirAsync(string juegoId, string estado, double? puntuacion, double horas)
        {
            var datos = new Dictionary<string, object?>
            {
                ["estado"] = estado,
                ["horasTotales"] = horas,
                ["fechaAnadido"] = DateTime.Now.ToString("dd-MM-yyyy")
            };

            // La puntuación es opcional: solo se guarda si el usuario la ha puesto
            if (puntuacion.HasValue)
                datos["puntuacion"] = puntuacion.Value;

            await FirebaseService.PatchAsync(RutaBiblioteca + "/" + juegoId, datos);
        }

        // MODIFICACIÓN: cambia estado y puntuación (PATCH modifica únicamente los campos indicados).
        // Una puntuación null borra el campo (quita la valoración).
        public async Task ModificarAsync(string juegoId, string estado, double? puntuacion, double horas)
        {
            var datos = new Dictionary<string, object?>
            {
                ["estado"] = estado,
                ["puntuacion"] = puntuacion,
                ["horasTotales"] = horas
            };

            await FirebaseService.PatchAsync(RutaBiblioteca + "/" + juegoId, datos);
        }

        // BAJA: elimina el juego de la biblioteca y, a la vez, todas sus sesiones.
        // Se hace en UNA sola actualización multipath: o se borra todo o no se borra nada.
        public async Task EliminarAsync(string juegoId)
        {
            string uid = Session.Uid;

            // Un valor null en una ruta significa "borrar ese nodo"
            var cambios = new Dictionary<string, object?>
            {
                ["usuarios/" + uid + "/biblioteca/" + juegoId] = null
            };

            var sesiones = await FirebaseService
                .GetAsync<Dictionary<string, Sesion>>("usuarios/" + uid + "/sesiones");

            if (sesiones != null)
            {
                foreach (var sesion in sesiones)
                {
                    if (sesion.Value != null && sesion.Value.JuegoId == juegoId)
                        cambios["usuarios/" + uid + "/sesiones/" + sesion.Key] = null;
                }
            }

            // PATCH sobre la raíz con rutas completas = actualización multipath
            await FirebaseService.PatchAsync("", cambios);
        }
    }
}
