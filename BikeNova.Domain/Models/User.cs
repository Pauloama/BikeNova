using System.ComponentModel.DataAnnotations;
using BikeNova.Domain.Enums;

namespace BikeNova.Domain.Models;

public class User
{
    [Key]
    public int Id { get; set; }
    
    [Required(ErrorMessage = "O nome do usuário é obrigatório.")]
    public string Username { get; private set; } = string.Empty;
    public byte[] PasswordHash { get; private set; } = Array.Empty<byte>();
    public byte[] PasswordSalt { get; private set; } = Array.Empty<byte>();
    public BikePlans Plan { get; private set; }

    protected User() { }

    public User(string username, BikePlans plan)
    {
        Username = username;
        Plan = plan;
    }

    public void Update(string username, BikePlans plan)
    {
        Username = username;
        Plan = plan;
    }

    public void SetPassword(byte[] passwordHash, byte[] passwordSalt)
    {
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
    }
}