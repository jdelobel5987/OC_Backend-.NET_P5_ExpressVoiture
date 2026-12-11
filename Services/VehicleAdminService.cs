using ExpressVoiture.Interfaces;
using ExpressVoiture.Models.Entities;
using ExpressVoiture.Models.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace ExpressVoiture.Services;

public class VehicleAdminService(
    IBrandRepository brandRepository,
    IModelRepository modelRepository,
    IVehicleRepository vehicleRepository,
    IPurchaseRepository purchaseRepository,
    IVehicleListingRepository vehicleListingRepository,
    IUnitOfWork unitOfWork) : IVehicleAdminService
{
    public async Task<VehicleCreateViewModel> GetCreateModelAsync()
    {
        var brands = await brandRepository.GetAllOrderedAsync();

        var models = await modelRepository.GetAllOrderedAsync();

        var currentYear = DateTime.Today.Year;

        return new VehicleCreateViewModel
        {
            BrandOptions = [
                .. brands.Select(brand => new AdminOptionViewModel{
                    Id = brand.Id,
                    Name = brand.Name
                })
            ],

            ModelOptions = [
                .. models.Select(model => new AdminModelOptionViewModel{
                    Id = model.Id,
                    Name = model.Name,
                    BrandId = model.BrandId
                })
            ],

            YearOptions = [
                .. Enumerable
                    .Range(1990, currentYear - 1990 + 1)
                    .Reverse()
            ],

            PurchaseDate = DateOnly.FromDateTime(DateTime.Today),

            AvailabilityDate = DateOnly.FromDateTime(DateTime.Today)
        };
    }

    public async Task<int?> CreateAsync(VehicleCreateViewModel model)
    {
        var selectedModel = await modelRepository.GetByIdAsync(model.ModelId);

        if (selectedModel is null || selectedModel.BrandId != model.BrandId)
            return null;

        var vehicle = new Vehicle
        {
            Vin = string.IsNullOrWhiteSpace(model.Vin)
                ? null
                : model.Vin.Trim(),

            Year = model.Year,

            Version = string.IsNullOrWhiteSpace(model.Version)
                ? null
                : model.Version.Trim(),

            ModelId = model.ModelId
        };

        try
        {
            await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await vehicleRepository.AddAsync(vehicle);

                await unitOfWork.SaveChangesAsync();

                var purchase = new Purchase
                {
                    VehicleId = vehicle.Id,
                    Price = model.PurchasePrice,
                    Date = model.PurchaseDate
                };

                await purchaseRepository.AddAsync(purchase);

                if (model.IsAvailableForSale)
                {
                    var listing = new VehicleListing
                    {
                        VehicleId = vehicle.Id,
                        AvailabilityDate = model.AvailabilityDate!.Value,
                        AskingPrice = model.PurchasePrice + 500
                    };

                    await vehicleListingRepository.AddAsync(listing);
                }

                await unitOfWork.SaveChangesAsync();
            });

            return vehicle.Id;
        }
        catch (DbUpdateException)
        {
            return null;
        }

    }
}
