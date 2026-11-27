using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using VistaPreliminar.Models;
using VistaPreliminar.Services;

namespace VistaPreliminar
{
    // Parte de MainWindow dedicada a "Mi biblioteca": listar, filtrar, añadir, modificar y eliminar
    public partial class MainWindow
    {
        private List<ItemBiblioteca> _itemsBiblioteca = new List<ItemBiblioteca>();
        private List<Juego> _catalogo = new List<Juego>();

        // Modo del formulario: "ninguno", "detalle", "nuevo" o "editar"
        private string _modoBiblioteca = "ninguno";

        // Mientras hay una petición en curso se bloquean los botones
        private bool _bibliotecaOcupada = false;

        // Evita reaccionar a los cambios de selección hechos desde el código
        private bool _ignorarSeleccion = false;

        // ---------------------------------------------------------------
        // CARGA Y FILTRO
        // ---------------------------------------------------------------

        // Carga la biblioteca del usuario (/usuarios/{uid}/biblioteca) y la muestra
        private async Task CargarBibliotecaAsync()
        {
            BibliotecaEstado.Text = "Cargando biblioteca...";
            BibliotecaEstado.Visibility = Visibility.Visible;

            try
            {
                _itemsBiblioteca = await bibliotecaService.ObtenerItemsBiblioteca();
                AplicarFiltroBiblioteca();
            }
            catch (SesionCaducadaException)
            {
                VolverAlLogin();
            }
            catch (Exception ex)
            {
                BibliotecaEstado.Text = "Error: " + ex.Message;
                BibliotecaEstado.Visibility = Visibility.Visible;
            }
        }

        // Muestra la lista según el filtro de estado elegido y actualiza el total
        private void AplicarFiltroBiblioteca()
        {
            string filtro = CmbFiltroBiblioteca.SelectedValue as string ?? "Todos";

            List<ItemBiblioteca> lista = filtro == "Todos"
                ? _itemsBiblioteca
                : _itemsBiblioteca.Where(i => i.Estado == filtro).ToList();

            _ignorarSeleccion = true;
            ListaBiblioteca.ItemsSource = lista;
            _ignorarSeleccion = false;

            BibliotecaTotal.Text = filtro == "Todos"
                ? _itemsBiblioteca.Count + (_itemsBiblioteca.Count == 1 ? " juego" : " juegos")
                : lista.Count + " de " + _itemsBiblioteca.Count + " juegos";

            if (_itemsBiblioteca.Count == 0)
            {
                BibliotecaEstado.Text = "Todavía no tienes juegos en tu biblioteca.";
                BibliotecaEstado.Visibility = Visibility.Visible;
            }
            else if (lista.Count == 0)
            {
                BibliotecaEstado.Text = "No hay juegos con ese estado.";
                BibliotecaEstado.Visibility = Visibility.Visible;
            }
            else
            {
                BibliotecaEstado.Visibility = Visibility.Collapsed;
            }

            ReiniciarFormularioBiblioteca(false);
        }

        private void CmbFiltroBiblioteca_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;

            AplicarFiltroBiblioteca();
        }

        // ---------------------------------------------------------------
        // SELECCIÓN Y DETALLE
        // ---------------------------------------------------------------

        private void ListaBiblioteca_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_ignorarSeleccion) return;

            if (ListaBiblioteca.SelectedItem is not ItemBiblioteca item) return;

            OcultarMensajesBiblioteca();

            // El detalle muestra solo el juego seleccionado
            Juego juego = _catalogo.FirstOrDefault(j => j.Id == item.JuegoId)
                          ?? new Juego { Id = item.JuegoId, Titulo = item.Titulo };

            CmbJuego.ItemsSource = new List<Juego> { juego };
            CmbJuego.SelectedIndex = 0;
            CmbEstado.SelectedValue = item.Estado;
            CmbPuntuacion.SelectedValue = item.Puntuacion.HasValue
                ? item.Puntuacion.Value.ToString("0.#")
                : "Sin puntuar";

            TxtHoras.Text = item.HorasTotales.ToString("0.##");

            TxtDetalleBiblioteca.Text = "Añadido el " + item.FechaAnadido + "\n" + item.HorasTexto;
            if (item.PuntuacionTexto != "")
                TxtDetalleBiblioteca.Text += "\nNota: " + item.PuntuacionTexto;

            _modoBiblioteca = "detalle";
            ActualizarControlesBiblioteca();
        }

        // ---------------------------------------------------------------
        // BOTONES
        // ---------------------------------------------------------------

        // NUEVO: prepara el formulario para añadir un juego
        private async void BtnNuevoBib_Click(object sender, RoutedEventArgs e)
        {
            OcultarMensajesBiblioteca();

            try
            {
                if (_catalogo.Count == 0)
                    _catalogo = await juegoService.ObtenerTodosLosJuegos();
            }
            catch (SesionCaducadaException)
            {
                VolverAlLogin();
                return;
            }
            catch (Exception ex)
            {
                MostrarErrorBiblioteca(ex.Message);
                return;
            }

            // Solo se ofrecen los juegos que todavía no están en la biblioteca
            List<Juego> disponibles = _catalogo
                .Where(j => !_itemsBiblioteca.Any(i => i.JuegoId == j.Id))
                .OrderBy(j => j.Titulo)
                .ToList();

            if (disponibles.Count == 0)
            {
                MostrarErrorBiblioteca("Ya tienes todos los juegos del catálogo en tu biblioteca.");
                return;
            }

            _ignorarSeleccion = true;
            ListaBiblioteca.SelectedItem = null;
            _ignorarSeleccion = false;

            CmbJuego.ItemsSource = disponibles;
            CmbJuego.SelectedIndex = -1;
            CmbEstado.SelectedIndex = -1;
            CmbPuntuacion.SelectedIndex = 0;
            TxtHoras.Text = "0";
            TxtDetalleBiblioteca.Text = "";

            _modoBiblioteca = "nuevo";
            ActualizarControlesBiblioteca();
        }

        // MODIFICAR: permite cambiar el estado del juego seleccionado
        private void BtnModificarBib_Click(object sender, RoutedEventArgs e)
        {
            if (ListaBiblioteca.SelectedItem is not ItemBiblioteca) return;

            OcultarMensajesBiblioteca();
            _modoBiblioteca = "editar";
            ActualizarControlesBiblioteca();
        }

        // GUARDAR: valida y guarda (alta o modificación según el modo)
        private async void BtnGuardarBib_Click(object sender, RoutedEventArgs e)
        {
            OcultarMensajesBiblioteca();

            // Validación de campos obligatorios
            if (CmbEstado.SelectedValue is not string estado || string.IsNullOrWhiteSpace(estado))
            {
                MostrarErrorBiblioteca("Elige un estado.");
                return;
            }

            // Puntuación opcional: "Sin puntuar" = null
            double? puntuacion = null;
            if (CmbPuntuacion.SelectedValue is string textoNota && textoNota != "Sin puntuar")
                puntuacion = double.Parse(textoNota);

            if (puntuacion.HasValue && estado == "pendiente")
            {
                MostrarErrorBiblioteca("No puedes puntuar un juego que está pendiente.");
                return;
            }

            // Horas totales: número (admite coma o punto), no negativo
            string textoHoras = TxtHoras.Text.Trim().Replace(',', '.');
            if (textoHoras == "") textoHoras = "0";

            if (!double.TryParse(textoHoras, NumberStyles.Float, CultureInfo.InvariantCulture, out double horas)
                || horas < 0 || horas > 100000)
            {
                MostrarErrorBiblioteca("Las horas deben ser un número válido (0 o más).");
                return;
            }

            if (horas > 0 && estado == "pendiente")
            {
                MostrarErrorBiblioteca("Un juego pendiente no puede tener horas jugadas.");
                return;
            }

            if (_modoBiblioteca == "nuevo")
            {
                if (CmbJuego.SelectedItem is not Juego juego)
                {
                    MostrarErrorBiblioteca("Elige un juego del catálogo.");
                    return;
                }

                await EjecutarBibliotecaAsync(async () =>
                {
                    // Validación de la relación: el juego no puede estar ya en la biblioteca
                    if (await bibliotecaService.ExisteAsync(juego.Id))
                        throw new Exception("Ese juego ya está en tu biblioteca.");

                    await bibliotecaService.AnadirAsync(juego.Id, estado, puntuacion, horas);
                },
                "Operación completada: juego añadido a tu biblioteca.");
            }
            else if (_modoBiblioteca == "editar")
            {
                if (ListaBiblioteca.SelectedItem is not ItemBiblioteca item)
                {
                    MostrarErrorBiblioteca("Selecciona un juego de la lista.");
                    return;
                }

                await EjecutarBibliotecaAsync(
                    () => bibliotecaService.ModificarAsync(item.JuegoId, estado, puntuacion, horas),
                    "Operación completada: juego actualizado.");
            }
        }

        // ELIMINAR: pide confirmación y borra el juego (y sus sesiones)
        private async void BtnEliminarBib_Click(object sender, RoutedEventArgs e)
        {
            OcultarMensajesBiblioteca();

            if (ListaBiblioteca.SelectedItem is not ItemBiblioteca item)
            {
                MostrarErrorBiblioteca("Selecciona un juego de la lista.");
                return;
            }

            MessageBoxResult respuesta = MessageBox.Show(
                "¿Seguro que quieres eliminar \"" + item.Titulo + "\" de tu biblioteca?\n"
                + "También se borrarán sus sesiones de juego.",
                "Confirmar borrado",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (respuesta != MessageBoxResult.Yes) return;

            await EjecutarBibliotecaAsync(
                () => bibliotecaService.EliminarAsync(item.JuegoId),
                "Operación completada: juego eliminado de tu biblioteca.");
        }

        // LIMPIAR: vacía el formulario y la selección
        private void BtnLimpiarBib_Click(object sender, RoutedEventArgs e)
        {
            ReiniciarFormularioBiblioteca(true);
        }

        // ACTUALIZAR: vuelve a leer los datos de Firebase
        private async void BtnActualizarBib_Click(object sender, RoutedEventArgs e)
        {
            OcultarMensajesBiblioteca();

            _bibliotecaOcupada = true;
            ActualizarControlesBiblioteca();

            await CargarBibliotecaAsync();
            await CargarEstadisticasAsync();

            _bibliotecaOcupada = false;
            ActualizarControlesBiblioteca();

            MostrarOkBiblioteca("Datos actualizados.");
        }

        // ---------------------------------------------------------------
        // AYUDAS
        // ---------------------------------------------------------------

        // Ejecuta una operación contra Firebase: bloquea los botones mientras dura,
        // recarga los datos al terminar y muestra el resultado
        private async Task EjecutarBibliotecaAsync(Func<Task> operacion, string mensajeOk)
        {
            _bibliotecaOcupada = true;
            ActualizarControlesBiblioteca();

            try
            {
                await operacion();

                await CargarBibliotecaAsync();
                await CargarEstadisticasAsync();

                ReiniciarFormularioBiblioteca(false);
                MostrarOkBiblioteca(mensajeOk);
            }
            catch (SesionCaducadaException)
            {
                VolverAlLogin();
            }
            catch (Exception ex)
            {
                MostrarErrorBiblioteca(ex.Message);
            }
            finally
            {
                _bibliotecaOcupada = false;
                ActualizarControlesBiblioteca();
            }
        }

        // Activa o desactiva controles según el modo y si hay una petición en curso
        private void ActualizarControlesBiblioteca()
        {
            bool editando = _modoBiblioteca == "nuevo" || _modoBiblioteca == "editar";
            bool libre = !_bibliotecaOcupada;

            CmbJuego.IsEnabled = libre && _modoBiblioteca == "nuevo";
            CmbEstado.IsEnabled = libre && editando;
            CmbPuntuacion.IsEnabled = libre && editando;
            TxtHoras.IsEnabled = libre && editando;

            BtnNuevoBib.IsEnabled = libre;
            BtnGuardarBib.IsEnabled = libre && editando;
            BtnModificarBib.IsEnabled = libre && _modoBiblioteca == "detalle";
            BtnEliminarBib.IsEnabled = libre && (_modoBiblioteca == "detalle" || _modoBiblioteca == "editar");
            BtnLimpiarBib.IsEnabled = libre;
            BtnActualizarBib.IsEnabled = libre;

            switch (_modoBiblioteca)
            {
                case "nuevo": TxtModoBiblioteca.Text = "AÑADIR JUEGO"; break;
                case "editar": TxtModoBiblioteca.Text = "MODIFICAR JUEGO"; break;
                case "detalle": TxtModoBiblioteca.Text = "DETALLE"; break;
                default: TxtModoBiblioteca.Text = "SELECCIONA UN JUEGO"; break;
            }
        }

        private void ReiniciarFormularioBiblioteca(bool borrarMensajes)
        {
            _ignorarSeleccion = true;
            ListaBiblioteca.SelectedItem = null;
            _ignorarSeleccion = false;

            CmbJuego.ItemsSource = null;
            CmbEstado.SelectedIndex = -1;
            CmbPuntuacion.SelectedIndex = -1;
            TxtHoras.Text = "";
            TxtDetalleBiblioteca.Text = "";

            _modoBiblioteca = "ninguno";

            if (borrarMensajes)
                OcultarMensajesBiblioteca();

            ActualizarControlesBiblioteca();
        }

        private void MostrarErrorBiblioteca(string mensaje)
        {
            BibliotecaOk.Visibility = Visibility.Collapsed;
            BibliotecaError.Text = mensaje;
            BibliotecaError.Visibility = Visibility.Visible;
        }

        private void MostrarOkBiblioteca(string mensaje)
        {
            BibliotecaError.Visibility = Visibility.Collapsed;
            BibliotecaOk.Text = mensaje;
            BibliotecaOk.Visibility = Visibility.Visible;
        }

        private void OcultarMensajesBiblioteca()
        {
            BibliotecaError.Visibility = Visibility.Collapsed;
            BibliotecaOk.Visibility = Visibility.Collapsed;
        }
    }
}
