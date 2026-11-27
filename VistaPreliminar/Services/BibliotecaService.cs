using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VistaPreliminar.Models;

namespace VistaPreliminar.Services
{

    public class BibliotecaService
    {
        private static string RutaBiblioteca => "usuarios/" + Session.Uid + "/biblioteca";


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

        public async Task<List<ItemBiblioteca>> ObtenerItemsBiblioteca()
        {
            List<EntradaBiblioteca> entradas = await ObtenerBiblioteca();
            List<Juego> juegos = await new JuegoService().ObtenerTodosLosJuegos();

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

        public async Task<bool> ExisteAsync(string juegoId)
        {
            var entrada = await FirebaseService
                .GetAsync<EntradaBiblioteca>(RutaBiblioteca + "/" + juegoId);

            return entrada != null;
        }


        public async Task AnadirAsync(string juegoId, string estado, double? puntuacion, double horas)
        {
            var datos = new Dictionary<string, object?>
            {
                ["estado"] = estado,
                ["horasTotales"] = horas,
                ["fechaAnadido"] = DateTime.Now.ToString("dd-MM-yyyy")
            };


            if (puntuacion.HasValue)
                datos["puntuacion"] = puntuacion.Value;

            await FirebaseService.PatchAsync(RutaBiblioteca + "/" + juegoId, datos);
        }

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

        public async Task EliminarAsync(string juegoId)
        {
            string uid = Session.Uid;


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


            await FirebaseService.PatchAsync("", cambios);
        }
    }
}
