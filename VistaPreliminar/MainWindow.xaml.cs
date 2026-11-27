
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
        private readonly FirebaseService firebaseService;

        private readonly JuegoService juegoService;

        public MainWindow(string idToken)
        {
            InitializeComponent();

            _idToken = idToken;

            firebaseService = new FirebaseService(idToken);

            
            juegoService = new JuegoService(firebaseService);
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

        private void BtnBiblioteca_Click(
            object sender, RoutedEventArgs e)
        {
            ShowPage("Biblioteca");
        }

        private void BtnEstadisticas_Click(
            object sender, RoutedEventArgs e)
        {
            ShowPage("Estadisticas");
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
