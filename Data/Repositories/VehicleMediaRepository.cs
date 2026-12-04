using ExpressVoiture.Interfaces;
using ExpressVoiture.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpressVoiture.Data.Repositories;

public class VehicleMediaRepository(
    ApplicationDbContext context) : Repository<VehicleMedia>(context), IVehicleMediaRepository
{
    public async Task<IEnumerable<VehicleMedia>> GetAllOrderedAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(media => media.Vehicle)
                .ThenInclude(vehicle => vehicle.Model)
                    .ThenInclude(model => model.Brand)
            .OrderBy(media => media.Vehicle.Model.Brand.Name)
            .ThenBy(media => media.Vehicle.Model.Name)
            .ThenBy(media => media.Vehicle.Year)
            .ThenBy(media => media.Name)
            .ToListAsync();
    }

    public async Task<VehicleMedia?> GetPrimaryByVehicleIdAsync(int vehicleId)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(media =>
                media.VehicleId == vehicleId &&
                media.IsPrimary);
    }

    public async Task<IEnumerable<VehicleMedia>> GetByVehicleIdAsync(int vehicleId)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(media => media.Vehicle)
                .ThenInclude(vehicle => vehicle.Model)
                    .ThenInclude(model => model.Brand)
            .Where(media => media.VehicleId == vehicleId)
            .OrderBy(media => media.Name)
            .ToListAsync();
    }

    public async Task<VehicleMedia?> GetTrackedByIdAsync(int id)
    {
        return await _dbSet
            .FirstOrDefaultAsync(media => media.Id == id);
    }

    public async Task<VehicleMedia?> GetTrackedPrimaryByVehicleIdAsync(int vehicleId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(media =>
                media.VehicleId == vehicleId &&
                media.IsPrimary);
    }
}
