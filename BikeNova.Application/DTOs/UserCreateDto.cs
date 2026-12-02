using System.ComponentModel.DataAnnotations;
using BikeNova.Domain.Enums;

namespace BikeNova.Application.DTOs;

public class UserCreateDto
{
    [Required(ErrorMessage = "O nome do usuário é obrigatório.")]
    public string Username { get; set; } = string.Empty;
    public BikePlans Plan { get; set; }
}
