# Sistema de Tickets de Ingreso de Vehículos

## 📋 Descripción
Sistema Windows Forms en C# para gestionar la generación de tickets de ingreso de:
- 🚗 Carros
- 🏍️ Motos
- 🏗️ Maquinaria

## 🎯 Características Principales

### 1. **Registro de Vehículos**
   - Entrada de datos del propietario
   - Información del vehículo (placa, marca, modelo, color)
   - Clasificación por tipo (carro, moto, maquinaria)
   - Foto o captura de referencia

### 2. **Generación de Tickets**
   - Numeración automática secuencial
   - Código QR para escaneo rápido
   - Fecha y hora de entrada
   - Información de tarifa

### 3. **Gestión de Parqueo**
   - Registro de entrada/salida
   - Cálculo automático de tarifa
   - Historial de vehículos
   - Ocupación del parqueo

### 4. **Reportes y Estadísticas**
   - Ingresos por período
   - Ocupación diaria
   - Vehículos más frecuentes
   - Generación de reportes PDF

## 📁 Estructura del Proyecto

```
vehicle-ticket-system/
├── VehicleTicketSystem/
│   ├── Forms/
│   │   ├── MainForm.cs
│   │   ├── RegistroVehiculoForm.cs
│   │   ├── GenerarTicketForm.cs
│   │   ├── ReportesForm.cs
│   │   └── ConfiguracionForm.cs
│   ├── Models/
│   │   ├── Vehiculo.cs
│   │   ├── Ticket.cs
│   │   ├── TipoVehiculo.cs
│   │   └── Tarifa.cs
│   ├── Data/
│   │   ├── DatabaseManager.cs
│   │   └── DataInitializer.cs
│   ├── Services/
│   │   ├── TicketService.cs
│   │   ├── VehiculoService.cs
│   │   ├── ReporteService.cs
│   │   └── QRCodeGenerator.cs
│   ├── Utilities/
│   │   ├── Constants.cs
│   │   └── Helpers.cs
│   └── Program.cs
└── README.md
```

## 🚀 Requisitos
- .NET Framework 4.7.2 o superior
- Visual Studio 2019+
- SQLite o SQL Server (configurable)
- ZXing.Net (para códigos QR)

## 📦 Dependencias NuGet
```
ZXing.Net
System.Data.SQLite
Newtonsoft.Json
```

## 🔧 Instalación

1. Clonar el repositorio
```bash
git clone https://github.com/jsystemserviciosbo-coder/vehicle-ticket-system.git
```

2. Abrir la solución en Visual Studio

3. Restaurar paquetes NuGet

4. Compilar la solución

5. Ejecutar el programa

## 💾 Base de Datos

El sistema utiliza SQLite por defecto. Las tablas principales son:
- **Vehiculos**: Registro de vehículos
- **Tickets**: Tickets generados
- **Tarifas**: Configuración de precios
- **Ingresos**: Registro de pagos

## 👤 Autor
jsystemserviciosbo-coder

## 📄 Licencia
MIT
