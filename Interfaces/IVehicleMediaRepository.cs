using ExpressVoiture.Models.Entities;

namespace ExpressVoiture.Interfaces;

public interface IVehicleMediaRepository : IRepository<VehicleMedia>
{
    Task<IEnumerable<VehicleMedia>> GetAllOrderedAsync();

    Task<VehicleMedia?> GetPrimaryByVehicleIdAsync(int vehicleId);

    Task<IEnumerable<VehicleMedia>> GetByVehicleIdAsync(int vehicleId);

    Task<VehicleMedia?> GetTrackedByIdAsync(int id);

    Task<VehicleMedia?> GetTrackedPrimaryByVehicleIdAsync(int vehicleId);
}
