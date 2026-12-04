using ExpressVoiture.Interfaces;
using ExpressVoiture.Models.ViewModels.Admin;

namespace ExpressVoiture.Services;

public class AdminDashboardService(
    IVehicleRepository vehicleRepository,
    IPurchaseRepository purchaseRepository,
    IRepairRepository repairRepository,
    IVehicleListingRepository vehicleListingRepository,
    IVehicleMediaRepository mediaRepository)
    : IAdminDashboardService
{
    public async Task<AdminDashboardViewModel> GetDashboardAsync(int? vehicleId)
    {
        var vehicles = (await vehicleRepository.GetSelectorOptionsAsync())
                        .ToList();

        var selectedVehicleId =
            vehicleId.HasValue && vehicles.Any(v => v.Id == vehicleId.Value)
                ? vehicleId
                : null;

        var selectedMedias =
            selectedVehicleId.HasValue
                ? await mediaRepository.GetByVehicleIdAsync(selectedVehicleId.Value)
                : [];

        var selectedVehicle =
            selectedVehicleId.HasValue
                ? await vehicleRepository.GetAdminDetailsByIdAsync(selectedVehicleId.Value)
                : null;

        var selectedPurchase =
            selectedVehicleId.HasValue
                ? await purchaseRepository.GetByVehicleIdAsync(selectedVehicleId.Value)
                : null;

        var selectedRepairs =
            selectedVehicleId.HasValue
                ? await repairRepository.GetByVehicleIdAsync(selectedVehicleId.Value)
                : [];

        var selectedListing =
            selectedVehicleId.HasValue
                ? await vehicleListingRepository.GetByVehicleIdAsync(selectedVehicleId.Value)
                : null;

        return new AdminDashboardViewModel
        {
            SelectedVehicleId = selectedVehicleId,

            Vehicles = [.. vehicles.Select(v => new AdminVehicleOptionViewModel
                {
                    Id = v.Id,
                    DisplayName = $"{v.BrandName} {v.ModelName} - {v.Year}"

                })],

            SelectedVehicle = selectedVehicle is null
                ? null
                : new AdminVehicleDetailsViewModel
                {
                    Id = selectedVehicle.Id,
                    Vin = selectedVehicle.Vin,
                    Year = selectedVehicle.Year,
                    Version = selectedVehicle.Version,
                    BrandName = selectedVehicle.BrandName,
                    ModelName = selectedVehicle.ModelName
                },

            PurchaseBlock = new AdminPurchaseBlockViewModel
            {
                VehicleId = selectedVehicleId,

                Purchase = selectedPurchase is null
                    ? null
                    : new AdminPurchaseViewModel
                    {
                        Id = selectedPurchase.Id,
                        VehicleId = selectedPurchase.VehicleId,
                        Price = selectedPurchase.Price,
                        Date = selectedPurchase.Date
                    }
            },

            RepairsBlock = new AdminRepairsBlockViewModel
            {
                VehicleId = selectedVehicleId,

                Repairs = [
                    ..selectedRepairs.Select(repair => new AdminRepairViewModel{
                        Id = repair.Id,
                        VehicleId = repair.vehicleId,
                        RepairTypeId = repair.RepairTypeId,
                        RepairTypeName = repair.RepairTypeName,
                        Price = repair.Price
                    })
                ]
            },

            ListingBlock = new AdminVehicleListingBlockViewModel
            {
                VehicleId = selectedVehicleId,

                Listing = selectedListing is null
                    ? null
                    : new AdminVehicleListingViewModel
                    {
                        Id = selectedListing.Id,
                        VehicleId = selectedListing.VehicleId,
                        AvailabilityDate = selectedListing.AvailabilityDate,
                        AskingPrice =  selectedListing.AskingPrice,
                        SaleDate = selectedListing.SaleDate,
                        SalePrice = selectedListing.SalePrice
                    }
            },

            MediaBlock = new AdminVehicleMediaBlockViewModel
            {
                VehicleId = selectedVehicleId,

                Medias = [
                    ..selectedMedias.Select(media => new AdminVehicleMediaViewModel{
                        Id = media.Id,
                        Name = media.Name,
                        Url = media.Url,
                        IsPrimary = media.IsPrimary
                    })
                ]
            }
        };
    }
}
