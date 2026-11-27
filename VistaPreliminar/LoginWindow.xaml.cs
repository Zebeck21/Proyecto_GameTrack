using System;
using System.Windows;
using VistaPreliminar.Services;

namespace VistaPreliminar
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            TxtCorreo.Focus();
        }

        private async void BtnEntrar_Click(object sender, RoutedEventArgs e)
        {
            string correo = TxtCorreo.Text.Trim();
            string password = TxtPassword.Password;

            // Validación antes de llamar a Firebase
            if (correo.Length == 0 || password.Length == 0)
            {
                MostrarError("Escribe tu correo y tu contraseña.");
                return;
            }

            if (!correo.Contains("@"))
            {
                MostrarError("El correo no tiene un formato válido.");
                return;
            }

            // Estado "cargando": se bloquea el botón mientras dura la petición
            TxtError.Visibility = Visibility.Collapsed;
            TxtCargando.Visibility = Visibility.Visible;
            BtnEntrar.IsEnabled = false;

            try
            {
                await AuthService.LoginAsync(correo, password);

                MainWindow principal = new MainWindow(Session.IdToken, correo);
                Application.Current.MainWindow = principal;
                principal.Show();
                Close();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
                TxtPassword.Clear();
            }
            finally
            {
                TxtCargando.Visibility = Visibility.Collapsed;
                BtnEntrar.IsEnabled = true;
            }
        }

        private void MostrarError(string mensaje)
        {
            TxtError.Text = mensaje;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}
