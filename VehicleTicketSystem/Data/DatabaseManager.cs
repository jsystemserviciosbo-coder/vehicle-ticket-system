using System;
using System.Data.SQLite;
using System.IO;

namespace VehicleTicketSystem.Data
{
    /// <summary>
    /// Gestor de conexiones y operaciones de base de datos
    /// </summary>
    public class DatabaseManager
    {
        private const string DbFileName = "VehicleTicketSystem.db";
        public string ConnectionString { get; private set; }

        public DatabaseManager()
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DbFileName);
            ConnectionString = $"Data Source={dbPath};Version=3;";
        }

        /// <summary>
        /// Inicializa la base de datos creando las tablas si no existen
        /// </summary>
        public void InitializeDatabase()
        {
            try
            {
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    CreateTables(connection);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al inicializar la base de datos: {ex.Message}");
            }
        }

        private void CreateTables(SQLiteConnection connection)
        {
            string[] createTableScripts = new string[]
            {
                // Tabla de Tarifas
                @"CREATE TABLE IF NOT EXISTS Tarifas (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TipoVehiculo INTEGER NOT NULL,
                    PorHora REAL NOT NULL,
                    PorDia REAL NOT NULL,
                    Minimo REAL NOT NULL,
                    Activa BOOLEAN DEFAULT 1,
                    FechaCreacion DATETIME DEFAULT CURRENT_TIMESTAMP,
                    Descripcion TEXT
                );",

                // Tabla de Vehículos
                @"CREATE TABLE IF NOT EXISTS Vehiculos (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Placa TEXT NOT NULL UNIQUE,
                    Propietario TEXT NOT NULL,
                    Telefono TEXT,
                    Email TEXT,
                    Marca TEXT,
                    Modelo TEXT,
                    Color TEXT,
                    Tipo INTEGER NOT NULL,
                    Observaciones TEXT,
                    Foto BLOB,
                    FechaRegistro DATETIME DEFAULT CURRENT_TIMESTAMP,
                    Activo BOOLEAN DEFAULT 1
                );",

                // Tabla de Tickets
                @"CREATE TABLE IF NOT EXISTS Tickets (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    NumeroTicket TEXT NOT NULL UNIQUE,
                    IdVehiculo INTEGER NOT NULL,
                    FechaIngreso DATETIME NOT NULL,
                    FechaSalida DATETIME,
                    Tarifa REAL NOT NULL,
                    Monto REAL DEFAULT 0,
                    Estado TEXT DEFAULT 'Activo',
                    QRCode TEXT,
                    Observaciones TEXT,
                    IdTarifa INTEGER,
                    FOREIGN KEY (IdVehiculo) REFERENCES Vehiculos(Id),
                    FOREIGN KEY (IdTarifa) REFERENCES Tarifas(Id)
                );",

                // Tabla de Ingresos
                @"CREATE TABLE IF NOT EXISTS Ingresos (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    IdTicket INTEGER NOT NULL,
                    Monto REAL NOT NULL,
                    FechaPago DATETIME DEFAULT CURRENT_TIMESTAMP,
                    MetodoPago TEXT DEFAULT 'Efectivo',
                    Referencia TEXT,
                    FOREIGN KEY (IdTicket) REFERENCES Tickets(Id)
                );",

                // Tabla de Auditoría
                @"CREATE TABLE IF NOT EXISTS Auditoria (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Accion TEXT NOT NULL,
                    Usuario TEXT,
                    Tabla TEXT,
                    IdRegistro INTEGER,
                    FechaAccion DATETIME DEFAULT CURRENT_TIMESTAMP,
                    Detalles TEXT
                );"
            };

            foreach (var script in createTableScripts)
            {
                using (var command = new SQLiteCommand(script, connection))
                {
                    command.ExecuteNonQuery();
                }
            }

            // Insertar tarifas por defecto si no existen
            InsertarTarifasDefault(connection);
        }

        private void InsertarTarifasDefault(SQLiteConnection connection)
        {
            try
            {
                string checkQuery = "SELECT COUNT(*) FROM Tarifas";
                using (var command = new SQLiteCommand(checkQuery, connection))
                {
                    int count = (int)(long)command.ExecuteScalar();
                    if (count == 0)
                    {
                        string[] insertScripts = new string[]
                        {
                            @"INSERT INTO Tarifas (TipoVehiculo, PorHora, PorDia, Minimo, Descripcion) 
                              VALUES (1, 5000, 30000, 2000, 'Tarifa para Carros');",
                            @"INSERT INTO Tarifas (TipoVehiculo, PorHora, PorDia, Minimo, Descripcion) 
                              VALUES (2, 2000, 12000, 1000, 'Tarifa para Motos');",
                            @"INSERT INTO Tarifas (TipoVehiculo, PorHora, PorDia, Minimo, Descripcion) 
                              VALUES (3, 8000, 40000, 5000, 'Tarifa para Maquinaria');"
                        };

                        foreach (var script in insertScripts)
                        {
                            using (var command2 = new SQLiteCommand(script, connection))
                            {
                                command2.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch { /* Las tarifas pueden no ser insertadas */ }
        }
    }
}
