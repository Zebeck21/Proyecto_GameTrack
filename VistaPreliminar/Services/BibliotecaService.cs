using System.Collections.Generic;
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
    }
}
