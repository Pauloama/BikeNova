using BikeNova.Domain.Models;

namespace BikeNova.Domain.Repositories.Interfaces;

public interface IAuthRepository
{
    Task<int> Register(User user, string password);
    Task<string> Login(string username, string password);
    Task<bool> ExistingUser(string username);
}