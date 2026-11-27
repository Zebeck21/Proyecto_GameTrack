using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VistaPreliminar.Models;
using VistaPreliminar.Services;

namespace VistaPreliminar
{
    public partial class MainWindow : Window
    {
        private readonly Brush Gold =
            new SolidColorBrush(Color.FromRgb(212, 175, 55));

        private readonly Brush Muted =
            new SolidColorBrush(Color.FromRgb(133, 139, 150));

        private readonly Brush ActiveBackground =
            new SolidColorBrush(Color.FromRgb(23, 35, 51));

        private readonly string _idToken;

        private readonly JuegoService juegoService;
        private readonly BibliotecaService bibliotecaService;

        public MainWindow(string idToken, string correo)
        {
            InitializeComponent();

            _idToken = idToken;
            txtNombreUsuario.Text = correo;

            juegoService = new JuegoService();
            bibliotecaService = new BibliotecaService();

            Loaded += async (s, e) =>
            {
                ActualizarControlesBiblioteca();

                await CargarCatalogoAsync();
                await CargarBibliotecaAsync();
                await CargarEstadisticasAsync();
            };
        }

        private void ocultarPantallas()
        {

            PageInicio.Visibility = Visibility.Collapsed;
            PageCatalogo.Visibility = Visibility.Collapsed;
            PageBiblioteca.Visibility = Visibility.Collapsed;
            PageEstadisticas.Visibility = Visibility.Collapsed;

           
        }

        private void ActivateButton(Button button)
        {
            button.Background = ActiveBackground;
            button.Foreground = Gold;
        }

        private void BtnInicio_Click(
            object sender, RoutedEventArgs e)
        {
            ocultarPantallas();
            PageInicio.Visibility = Visibility.Visible;
        }

        private void BtnCatalogo_Click(
            object sender, RoutedEventArgs e)
        {
            ocultarPantallas();
            PageCatalogo.Visibility = Visibility.Visible;
        }

        private async void BtnBiblioteca_Click(
            object sender, RoutedEventArgs e)
        {
            ocultarPantallas();
            PageBiblioteca.Visibility = Visibility.Visible;

            await CargarBibliotecaAsync();
        }

        private async void BtnEstadisticas_Click(
            object sender, RoutedEventArgs e)
        {
            ocultarPantallas();
            PageEstadisticas.Visibility = Visibility.Visible;

            await CargarEstadisticasAsync();
        }

        private void BtnRegistrar_Click(
            object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Aquí podrás registrar una nueva partida.",
                "KATANA PLAYLOG",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await CargarJuegosDestacados();
        }

        private async Task CargarJuegosDestacados()
        {
            try
            {
                List<Juego> juegos =
                    await juegoService.ObtenerJuegosDestacados();

                ItemsJuegosDestacados.ItemsSource = juegos;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los juegos destacados: "
                    + ex.Message,
                    "Firebase",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        private async Task CargarCatalogoAsync()
        {
            CatalogoEstado.Text = "Cargando catálogo...";
            CatalogoEstado.Visibility = Visibility.Visible;

            try
            {
                List<Juego> juegos = await juegoService.ObtenerTodosLosJuegos();

                juegos = juegos.OrderBy(j => j.Titulo).ToList();


                _catalogo = juegos;

                ListaJuegos.ItemsSource = juegos;
                CatalogoTotal.Text = juegos.Count + (juegos.Count == 1 ? " juego" : " juegos");

                if (juegos.Count == 0)
                {
                    CatalogoEstado.Text = "No hay juegos en el catálogo.";
                    CatalogoEstado.Visibility = Visibility.Visible;
                }
                else
                {
                    CatalogoEstado.Visibility = Visibility.Collapsed;
                }
            }
            catch (SesionCaducadaException)
            {
                VolverAlLogin();
            }
            catch (Exception ex)
            {
                CatalogoEstado.Text = "Error: " + ex.Message;
                CatalogoEstado.Visibility = Visibility.Visible;
            }
        }

        private async Task CargarEstadisticasAsync()
        {
            EstadisticasEstado.Text = "Cargando estadísticas...";
            EstadisticasEstado.Visibility = Visibility.Visible;

            try
            {
                List<EntradaBiblioteca> biblioteca = await bibliotecaService.ObtenerBiblioteca();

                TxtJuegosObtenidos.Text = biblioteca.Count.ToString();
                TxtCompletados.Text = biblioteca.Count(b => b.Estado == "completado").ToString();
                TxtEnCurso.Text = biblioteca.Count(b => b.Estado == "en curso").ToString();
                TxtHorasJugadas.Text = biblioteca.Sum(b => b.HorasTotales).ToString("0.#") + " h";

                if (biblioteca.Count == 0)
                {
                    EstadisticasEstado.Text = "Todavía no tienes juegos en tu biblioteca.";
                    EstadisticasEstado.Visibility = Visibility.Visible;
                }
                else
                {
                    EstadisticasEstado.Visibility = Visibility.Collapsed;
                }
            }
            catch (SesionCaducadaException)
            {
                VolverAlLogin();
            }
            catch (Exception ex)
            {
                EstadisticasEstado.Text = "Error: " + ex.Message;
                EstadisticasEstado.Visibility = Visibility.Visible;
            }
        }


        private void VolverAlLogin()
        {
            LoginWindow login = new LoginWindow();
            Application.Current.MainWindow = login;
            login.Show();
            Close();
        }

        private void Juego_Click(object sender, RoutedEventArgs e)
        {

            if (sender is Button boton &&
                boton.Tag is Juego juego)
            {
                VentanaHija ventana =
                    new VentanaHija(juego);

                ventana.Owner = this;

                ventana.ShowDialog();
            }

        }

    }
}