namespace VehicleTicketSystem.Utilities
{
    /// <summary>
    /// Constantes del sistema
    /// </summary>
    public static class Constants
    {
        // Configuración de la aplicación
        public const string NOMBRE_APLICACION = "Sistema de Tickets de Vehículos";
        public const string VERSION = "1.0.0";
        public const string EMPRESA = "Sistema Servicios BO";

        // Estados de tickets
        public const string ESTADO_ACTIVO = "Activo";
        public const string ESTADO_PAGADO = "Pagado";
        public const string ESTADO_CANCELADO = "Cancelado";

        // Métodos de pago
        public const string METODO_EFECTIVO = "Efectivo";
        public const string METODO_TARJETA = "Tarjeta";
        public const string METODO_CHEQUE = "Cheque";
        public const string METODO_TRANSFERENCIA = "Transferencia";

        // Mensajes
        public const string MSG_EXITO = "Operación realizada con éxito";
        public const string MSG_ERROR = "Error en la operación";
        public const string MSG_CONFIRMACION = "¿Desea continuar?";
        public const string MSG_REGISTRO_DUPLICADO = "Este registro ya existe en el sistema";

        // Formato de números
        public const string FORMATO_MONEDA = "C2";
        public const string FORMATO_FECHA = "dd/MM/yyyy HH:mm:ss";
    }
}
