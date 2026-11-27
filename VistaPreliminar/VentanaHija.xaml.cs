using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VistaPreliminar.Models;


namespace VistaPreliminar
{
    /// <summary>
    /// Lógica de interacción para VentanaHija.xaml
    /// </summary>
    public partial class VentanaHija : Window
    {
        private string idJuego;

        public VentanaHija(Juego juego)
        {
            InitializeComponent();

            DataContext = juego;

        }

        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }   


    }
}
