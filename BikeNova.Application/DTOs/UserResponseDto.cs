using BikeNova.Domain.Enums;

namespace BikeNova.Application.DTOs;

public class UserResponseDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public BikePlans Plan { get; set; }
}
