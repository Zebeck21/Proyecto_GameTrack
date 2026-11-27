using System.Collections.Generic;
using System.Threading.Tasks;
using VistaPreliminar.Models;

namespace VistaPreliminar.Services
{

    public class JuegoService
    {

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
                        elemento.Value.Id = elemento.Key;

                        elemento.Value.CaratulaRuta =
                            CaratulaService.ObtenerRuta(elemento.Value.CaratulaUrl);

                        juegos.Add(elemento.Value);
                    }
                }
            }

            return juegos;
        }


        public async Task<List<Juego>> ObtenerJuegosDestacados()
        {
            List<Juego> juegos = await ObtenerTodosLosJuegos();

            return juegos.FindAll(j => j.Destacado);
        }
    }
}
