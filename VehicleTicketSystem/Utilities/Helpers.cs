using System;
using System.Text.RegularExpressions;

namespace VehicleTicketSystem.Utilities
{
    /// <summary>
    /// Funciones auxiliares para el sistema
    /// </summary>
    public static class Helpers
    {
        /// <summary>
        /// Valida que una placa sea válida
        /// </summary>
        public static bool ValidarPlaca(string placa)
        {
            if (string.IsNullOrWhiteSpace(placa))
                return false;

            // Formato: AAA-123 o similar
            string pattern = @"^[A-Z0-9]{1,10}$";
            return Regex.IsMatch(placa.ToUpper(), pattern);
        }

        /// <summary>
        /// Valida que un email sea válido
        /// </summary>
        public static bool ValidarEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true; // Email es opcional

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email);
        }

        /// <summary>
        /// Valida que un teléfono sea válido
        /// </summary>
        public static bool ValidarTelefono(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                return true; // Teléfono es opcional

            string pattern = @"^[0-9+\-\s()]{7,20}$";
            return Regex.IsMatch(telefono);
        }

        /// <summary>
        /// Convierte bytes a imagen Base64
        /// </summary>
        public static string BytesToBase64(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return string.Empty;

            return Convert.ToBase64String(bytes);
        }

        /// <summary>
        /// Convierte Base64 a bytes
        /// </summary>
        public static byte[] Base64ToBytes(string base64String)
        {
            if (string.IsNullOrWhiteSpace(base64String))
                return null;

            try
            {
                return Convert.FromBase64String(base64String);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Obtiene el nombre del tipo de vehículo
        /// </summary>
        public static string ObtenerNombreTipoVehiculo(int tipo)
        {
            return tipo switch
            {
                1 => "Carro",
                2 => "Moto",
                3 => "Maquinaria",
                _ => "Desconocido"
            };
        }

        /// <summary>
        /// Calcula la duración entre dos fechas en formato legible
        /// </summary>
        public static string CalcularDuracionLegible(DateTime inicio, DateTime fin)
        {
            TimeSpan duracion = fin - inicio;
            string resultado = "";

            if (duracion.Days > 0)
                resultado += $"{duracion.Days}d ";

            if (duracion.Hours > 0)
                resultado += $"{duracion.Hours}h ";

            if (duracion.Minutes > 0)
                resultado += $"{duracion.Minutes}m";

            return string.IsNullOrWhiteSpace(resultado) ? "< 1 minuto" : resultado.Trim();
        }
    }
}
