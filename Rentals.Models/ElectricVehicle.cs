namespace Rentals.Models;

public class ElectricVehicle : Vehicle
{
    private double _batteryLevel;

    public double BatteryLevel
    {
        get => _batteryLevel;
        private set => _batteryLevel = Math.Clamp(value, 0, 100);
    }

    public ElectricVehicle(string brand) : base(brand)
    {
        BatteryLevel = 100;
    }

    public void ChargeBattery()
    {
        double lostCapacity = Math.Floor(Mileage / 1000);
        double newMax = 100 - lostCapacity;
        if (newMax < 0) newMax = 0;
        BatteryLevel = newMax;
    }
}
