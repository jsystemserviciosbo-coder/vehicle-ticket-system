using System;

namespace VehicleTicketSystem.Models
{
    /// <summary>
    /// Modelo que representa un ticket de ingreso
    /// </summary>
    public class Ticket
    {
        public int Id { get; set; }
        public string NumeroTicket { get; set; }
        public int IdVehiculo { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaSalida { get; set; }
        public decimal Tarifa { get; set; }
        public decimal Monto { get; set; }
        public string Estado { get; set; } // Activo, Pagado, Cancelado
        public string QRCode { get; set; }
        public string Observaciones { get; set; }
        public int IdTarifa { get; set; }

        public Ticket()
        {
            FechaIngreso = DateTime.Now;
            Estado = "Activo";
            NumeroTicket = GenerarNumeroTicket();
        }

        private static string GenerarNumeroTicket()
        {
            return "TK" + DateTime.Now.ToString("yyyyMMddHHmmss") + 
                   new Random().Next(1000, 9999).ToString();
        }

        public TimeSpan ObtenerDuracion()
        {
            if (FechaSalida.HasValue)
                return FechaSalida.Value - FechaIngreso;
            return DateTime.Now - FechaIngreso;
        }

        public decimal CalcularMonto()
        {
            var duracion = ObtenerDuracion();
            var horas = Math.Ceiling(duracion.TotalHours);
            Monto = (decimal)horas * Tarifa;
            return Monto;
        }
    }
}
