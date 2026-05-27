using Rentals.Models;

var car = new ElectricVehicle("Tesla");
bool running = true;

while (running)
{
    Console.WriteLine($"\n=== {car.Brand} - Km: {car.Mileage} - Bateria: {car.BatteryLevel}% ===");
    Console.WriteLine("1. Conducir");
    Console.WriteLine("2. Recargar Bateria");
    Console.WriteLine("3. Salir");
    Console.Write("Seleccione una opcion: ");

    if (!int.TryParse(Console.ReadLine(), out int option))
    {
        Console.WriteLine("Error: debe ingresar un numero valido.");
        continue;
    }

    switch (option)
    {
        case 1:
            Console.Write("Ingrese kilometros a conducir: ");
            if (!double.TryParse(Console.ReadLine(), out double km) || km < 0)
            {
                Console.WriteLine("Error: debe ingresar un numero valido (>= 0).");
                continue;
            }
            car.Drive(km);
            Console.WriteLine($"Condujo {km} km. Kilometraje total: {car.Mileage} km.");
            break;

        case 2:
            car.ChargeBattery();
            Console.WriteLine($"Bateria recargada al {car.BatteryLevel}%.");
            break;

        case 3:
            running = false;
            Console.WriteLine("Saliendo del programa...");
            break;

        default:
            Console.WriteLine("Opcion invalida. Use 1, 2 o 3.");
            break;
    }
}
