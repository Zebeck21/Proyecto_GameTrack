using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace VistaPreliminar
{
    /// <summary>
    /// Lógica de interacción para LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        // Necesario: sustituye esta URL si utilizas otra base de datos Firebase.
        // Debe terminar en / y no en .json.
        private const string FirebaseUrl = "https://console.firebase.google.com/project/gametrack-38554/database/gametrack-38554-default-rtdb/data/~2F?hl=es-419";

        private const string FirebaseApiKey = "AIzaSyBmDW3TWMqHmHs8pIearKw_JvgZ_qLzyyk";

        private static readonly HttpClient HttpClient = new HttpClient();

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string contrasena = txtPassword.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(contrasena))
            {
                MessageBox.Show("Por favor introduzca un email y una contraseña.",
                    "Error de inicio de sesión",
                    MessageBoxButton.OK, MessageBoxImage.Error);

                return;
            }
            try
            {
                var usuario = new
                {
                    email = email,
                    password = contrasena,
                    returnSecureToken = true
                };



                string json = JsonSerializer.Serialize(usuario);

                string url =
                     $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={FirebaseApiKey}";

                var contenido = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"
                );

                HttpResponseMessage respuesta =
                    await HttpClient.PostAsync(url, contenido);

                string resultado =
                    await respuesta.Content.ReadAsStringAsync();

                if (respuesta.IsSuccessStatusCode)
                {
                    MessageBox.Show("¡Login correcto!");

                    // 7. Abrir la ventana principal
                    using JsonDocument documento =
                    JsonDocument.Parse(resultado);

                    string idToken = documento.RootElement
                        .GetProperty("idToken")
                        .GetString()
                        ?? throw new Exception("Firebase no devolvió el idToken.");

                    MainWindow mainWindow = new MainWindow(idToken);

                    mainWindow.Show();

                    this.Close();
                }
                else
                {
                    using JsonDocument documento =
                        JsonDocument.Parse(resultado);

                    string error = documento.RootElement
                        .GetProperty("error")
                        .GetProperty("message")
                        .GetString() ?? "Error desconocido";

                    MessageBox.Show("Error de inicio de sesión: " + error);
                }


            }
            catch (HttpRequestException)
            {
                MessageBox.Show("No se pudo conectar con Firebase.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ha ocurrido un error: " + ex.Message);
            }

        }

    }
}
