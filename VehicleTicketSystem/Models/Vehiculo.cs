using System;

namespace VehicleTicketSystem.Models
{
    /// <summary>
    /// Modelo que representa un vehículo en el sistema
    /// </summary>
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; }
        public string Propietario { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Color { get; set; }
        public TipoVehiculo Tipo { get; set; }
        public string Observaciones { get; set; }
        public byte[] Foto { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        public Vehiculo()
        {
            FechaRegistro = DateTime.Now;
            Activo = true;
        }

        public override string ToString()
        {
            return $"{Placa} - {Propietario} ({Tipo})";
        }
    }
}
