using BikeNova.Domain.Enums;

namespace BikeNova.Application.DTOs;

public class BikeCreateDto
{
    public string Name { get; set; } = string.Empty;
    public bool Unlocked { get; set; } = false;
    public BikePlans UseTime { get; set; }
}