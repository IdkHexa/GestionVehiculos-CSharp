namespace Rentals.Models;

public class Vehicle
{
    public string Brand
    {
        get;
        set => field = value ?? throw new ArgumentNullException(nameof(Brand));
    }

    public double Mileage { get; protected set; }

    public Vehicle(string brand)
    {
        Brand = brand;
        Mileage = 0;
    }

    public void Drive(double kilometers)
    {
        if (kilometers < 0)
            throw new ArgumentOutOfRangeException(nameof(kilometers),
                "Los kilometros no pueden ser negativos.");
        Mileage += kilometers;
    }
}
