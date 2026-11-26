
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

        public MainWindow(string idToken)
        {
            InitializeComponent();

            _idToken = idToken;

            // El token ahora lo gestiona Session/FirebaseService (se renueva solo si caduca)
            juegoService = new JuegoService();
            bibliotecaService = new BibliotecaService();

            // Al abrirse la ventana, se cargan catálogo, biblioteca y estadísticas desde Firebase
            Loaded += async (s, e) =>
            {
                await CargarCatalogoAsync();
                await CargarBibliotecaAsync();
                await CargarEstadisticasAsync();
            };
        }

        private void ShowPage(string page)
        {
            // Ocultar todas las páginas
            PageInicio.Visibility = Visibility.Collapsed;
            PageCatalogo.Visibility = Visibility.Collapsed;
            PageBiblioteca.Visibility = Visibility.Collapsed;
            PageEstadisticas.Visibility = Visibility.Collapsed;

            // Desactivar todos los botones
            Button[] buttons =
            {
                BtnInicio,
                BtnCatalogo,
                BtnBiblioteca,
                BtnEstadisticas
            };

            foreach (Button button in buttons)
            {
                button.Background = Brushes.Transparent;
                button.Foreground = Muted;
            }

            // Mostrar la página seleccionada
            switch (page)
            {
                case "Inicio":
                    PageInicio.Visibility = Visibility.Visible;
                    PageTitle.Text = "INICIO";
                    ActivateButton(BtnInicio);
                    break;

                case "Catalogo":
                    PageCatalogo.Visibility = Visibility.Visible;
                    PageTitle.Text = "CATÁLOGO";
                    ActivateButton(BtnCatalogo);
                    break;

                case "Biblioteca":
                    PageBiblioteca.Visibility = Visibility.Visible;
                    PageTitle.Text = "MI BIBLIOTECA";
                    ActivateButton(BtnBiblioteca);
                    break;

                case "Estadisticas":
                    PageEstadisticas.Visibility = Visibility.Visible;
                    PageTitle.Text = "ESTADÍSTICAS";
                    ActivateButton(BtnEstadisticas);
                    break;
            }
        }

        private void ActivateButton(Button button)
        {
            button.Background = ActiveBackground;
            button.Foreground = Gold;
        }

        private void BtnInicio_Click(
            object sender, RoutedEventArgs e)
        {
            ShowPage("Inicio");
        }

        private void BtnCatalogo_Click(
            object sender, RoutedEventArgs e)
        {
            ShowPage("Catalogo");
        }

        private async void BtnBiblioteca_Click(
            object sender, RoutedEventArgs e)
        {
            ShowPage("Biblioteca");

            // Se recarga cada vez que se abre la página, para que esté al día
            await CargarBibliotecaAsync();
        }

        private async void BtnEstadisticas_Click(
            object sender, RoutedEventArgs e)
        {
            ShowPage("Estadisticas");

            // Se recalculan cada vez que se abre la página, para que estén al día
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

        // Carga el catálogo completo (/juegos) y lo muestra en la página Catálogo
        private async Task CargarCatalogoAsync()
        {
            CatalogoEstado.Text = "Cargando catálogo...";
            CatalogoEstado.Visibility = Visibility.Visible;

            try
            {
                List<Juego> juegos = await juegoService.ObtenerTodosLosJuegos();

                juegos = juegos.OrderBy(j => j.Titulo).ToList();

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

        // Carga la biblioteca del usuario (/usuarios/{uid}/biblioteca) y la muestra en Mi biblioteca
        private async Task CargarBibliotecaAsync()
        {
            BibliotecaEstado.Text = "Cargando biblioteca...";
            BibliotecaEstado.Visibility = Visibility.Visible;

            try
            {
                List<ItemBiblioteca> items = await bibliotecaService.ObtenerItemsBiblioteca();

                ListaBiblioteca.ItemsSource = items;

                if (items.Count == 0)
                {
                    BibliotecaEstado.Text = "Todavía no tienes juegos en tu biblioteca.";
                    BibliotecaEstado.Visibility = Visibility.Visible;
                }
                else
                {
                    BibliotecaEstado.Visibility = Visibility.Collapsed;
                }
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

        // Calcula las estadísticas a partir de la biblioteca del usuario (/usuarios/{uid}/biblioteca)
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

        // Sesión caducada: volver a la ventana de acceso
        private void VolverAlLogin()
        {
            LoginWindow login = new LoginWindow();
            Application.Current.MainWindow = login;
            login.Show();
            Close();
        }

        private void Juego_Click(object sender, RoutedEventArgs e)
        {


        }

    }
}
