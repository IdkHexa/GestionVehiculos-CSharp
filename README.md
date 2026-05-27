# Gestión de Vehículos — C# .NET

Parcial #2 — Electiva de Profundización I

Sistema de gestión de vehículos con herencia, aplicando separación en capas (Biblioteca de Clases + Aplicación de Consola).

## Estructura

```
GestionVehiculos-CSharp/
├── Rentals.Models/          # Biblioteca de clases (.dll)
│   ├── Vehicle.cs           # Clase padre: Brand, Mileage, Drive()
│   └── ElectricVehicle.cs   # Clase hija: BatteryLevel, ChargeBattery()
├── Rentals.UI/              # Aplicación de consola (.exe)
│   └── Program.cs           # Menú interactivo
├── Rentals.slnx             # Solución .NET
└── .gitignore
```

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Ejecutar

```powershell
dotnet run --project Rentals.UI
```

## Funcionalidades

- **Conducir**: Ingresa kilómetros, se actualiza el kilometraje total.
- **Recargar batería**: La capacidad máxima de recarga se degrada 1% cada 1000 km recorridos.
- **Validación**: Control de errores con `TryParse` en menú y entrada de kilómetros.
- **Encapsulamiento**: `Mileage` con `protected set`, `BatteryLevel` con `private set` + `Math.Clamp`.
