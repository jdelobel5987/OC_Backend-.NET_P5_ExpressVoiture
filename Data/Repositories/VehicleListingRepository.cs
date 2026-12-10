using ExpressVoiture.Interfaces;
using ExpressVoiture.Models.DTOs;
using ExpressVoiture.Models.DTOs.Admin;
using ExpressVoiture.Models.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace ExpressVoiture.Data.Repositories
{
    public class VehicleListingRepository(
        ApplicationDbContext context)
        : Repository<VehicleListing>(context), IVehicleListingRepository
    {
        public async Task<IEnumerable<VehicleListingItemSummaryDto>> GetAvailableVehicleSummariesAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(vl => vl.SaleDate == null)
                .Select(vl => new VehicleListingItemSummaryDto
                {
                    ListingId = vl.Id,
                    AskingPrice = vl.AskingPrice,
                    AvailabilityDate = vl.AvailabilityDate,
                    Year = vl.Vehicle.Year,
                    Version = vl.Vehicle.Version,
                    ModelName = vl.Vehicle.Model.Name,
                    BrandName = vl.Vehicle.Model.Brand.Name,
                    PrimaryMediaUrl = vl.Vehicle.Medias
                        .Where(media => media.IsPrimary)
                        .Select(media => media.Url)
                        .FirstOrDefault()
                })
                .ToListAsync();
        }

        public async Task<VehicleListingItemDetailsDto?> GetDetailsByIdAsync(int id)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(vl => vl.Id == id)
                .Select(vl => new VehicleListingItemDetailsDto
                {
                    ListingId = vl.Id,
                    VehicleId = vl.VehicleId,
                    AskingPrice = vl.AskingPrice,
                    AvailabilityDate = vl.AvailabilityDate,
                    Year = vl.Vehicle.Year,
                    Version = vl.Vehicle.Version,
                    ModelName = vl.Vehicle.Model.Name,
                    BrandName = vl.Vehicle.Model.Brand.Name,
                    Repairs = vl.Vehicle.Repairs
                        .Select(r => r.RepairType.Name)
                        .ToList(),
                    Medias = vl.Vehicle.Medias
                        .OrderByDescending(media => media.IsPrimary)
                        .ThenBy(media => media.Name)
                        .Select(media => new VehicleMediaItemDto
                        {
                            Id = media.Id,
                            Name = media.Name,
                            Url = media.Url,
                            IsPrimary = media.IsPrimary
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<string>> GetRepairTypeNamesAsync()
        {
            return await _context.RepairTypes
                .AsNoTracking()
                .OrderBy(repairType => repairType.Name)
                .Select(repairType => repairType.Name)
                .ToListAsync();
        }

        public async Task<AdminVehicleListingDto?> GetByVehicleIdAsync(int vehicleId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(listing => listing.VehicleId == vehicleId)
                .Select(listing => new AdminVehicleListingDto
                {
                    Id = listing.Id,
                    VehicleId = listing.VehicleId,
                    AvailabilityDate = listing.AvailabilityDate,
                    AskingPrice = listing.AskingPrice,
                    SaleDate = listing.SaleDate,
                    SalePrice = listing.SalePrice
                })
                .FirstOrDefaultAsync();
        }
    }
}
