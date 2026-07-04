using System;

namespace VehicleTicketSystem.Models
{
    /// <summary>
    /// Modelo que representa una tarifa de parqueo
    /// </summary>
    public class Tarifa
    {
        public int Id { get; set; }
        public TipoVehiculo TipoVehiculo { get; set; }
        public decimal PorHora { get; set; }
        public decimal PorDia { get; set; }
        public decimal Minimo { get; set; }
        public bool Activa { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Descripcion { get; set; }

        public Tarifa()
        {
            FechaCreacion = DateTime.Now;
            Activa = true;
        }

        public override string ToString()
        {
            return $"{TipoVehiculo} - ${PorHora}/hora - ${PorDia}/día";
        }
    }
}
