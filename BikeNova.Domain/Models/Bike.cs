using BikeNova.Domain.Enums;

namespace BikeNova.Domain.Models;

public class Bike
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public bool Unlocked { get; private set; } = false;
    public BikePlans UseTime { get; private set; }
    public BikeStation? BikeStation { get; private set; }

    protected Bike() { }

    public Bike(string name, BikePlans useTime, bool unlocked = false)
    {
        Name = name;
        UseTime = useTime;
        Unlocked = unlocked;
    }

    public void Update(string name, bool unlocked, BikePlans useTime)
    {
        Name = name;
        Unlocked = unlocked;
        UseTime = useTime;
    }
}