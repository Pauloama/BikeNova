using BikeNova.Domain.Models;

namespace BikeNova.Domain.Repositories.Interfaces;

public interface IBikeStationRepository
{
    Task<List<BikeStation>> GetAll();
    Task<BikeStation?> GetById(int id);
    Task<BikeStation> Add(BikeStation bikeStation);
    Task<BikeStation> Update(BikeStation bikeStation);
    Task<bool> Delete(int id);
    Task<BikeStation?> AddBike (int stationId, int bikeId);
    Task<BikeStation?> RemoveBike (int stationId, int bikeId);
}