using System;

namespace VistaPreliminar.Services
{
    // Guarda la sesión del usuario SOLO en memoria. La contraseña nunca se guarda.
    public static class Session
    {
        public static string IdToken { get; set; } = "";
        public static string RefreshToken { get; set; } = "";
        public static string Uid { get; set; } = "";
        public static string Email { get; set; } = "";
        public static DateTime Expira { get; set; } = DateTime.MinValue;

        public static bool EstaIniciada => !string.IsNullOrEmpty(IdToken);

        // Se considera caducada 1 minuto antes, para no usar un token justo al límite.
        public static bool HaCaducado => DateTime.UtcNow >= Expira.AddMinutes(-1);

        public static void Limpiar()
        {
            IdToken = "";
            RefreshToken = "";
            Uid = "";
            Email = "";
            Expira = DateTime.MinValue;
        }
    }
}
