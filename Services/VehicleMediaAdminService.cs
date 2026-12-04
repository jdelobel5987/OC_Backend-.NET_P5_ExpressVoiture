using ExpressVoiture.Interfaces;
using ExpressVoiture.Models.Entities;
using ExpressVoiture.Models.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace ExpressVoiture.Services;

public class VehicleMediaAdminService(
    IVehicleMediaRepository mediaRepository,
    IVehicleRepository vehicleRepository,
    IMediaStorageService mediaStorageService,
    IUnitOfWork unitOfWork)
    : IVehicleMediaAdminService
{
    public async Task<VehicleMediaIndexViewModel> GetIndexModelAsync(
        int? selectedVehicleId = null,
        int? editId = null)
    {
        var mediaToEdit = editId.HasValue
            ? await mediaRepository.GetByIdAsync(editId.Value)
            : null;

        selectedVehicleId ??= mediaToEdit?.VehicleId;
        
        var medias = selectedVehicleId.HasValue
            ? await mediaRepository.GetByVehicleIdAsync(selectedVehicleId.Value)
            : await mediaRepository.GetAllOrderedAsync();

        var vehicles = (await vehicleRepository.GetSelectorOptionsAsync()).ToList();

        var vehicleOptions = vehicles
            .Select(vehicle => new AdminVehicleOptionViewModel
            {
                Id = vehicle.Id,
                DisplayName = $"{vehicle.BrandName} " + $"{vehicle.ModelName} - " + $"{vehicle.Year}"
            })
            .ToList();

        var page = new VehicleMediaIndexViewModel
        {
            SelectedVehicleId = selectedVehicleId,

            VehicleOptions = [.. vehicleOptions],

            Medias =
            [
                .. medias.Select(media =>
                    new VehicleMediaListItemViewModel
                    {
                        Id = media.Id,
                        VehicleId = media.VehicleId,
                        VehicleName =
                            $"{media.Vehicle.Model.Brand.Name} " +
                            $"{media.Vehicle.Model.Name} - " +
                            $"{media.Vehicle.Year}",
                        Name = media.Name,
                        Url = media.Url,
                        IsPrimary = media.IsPrimary
                    })
            ],

            CreateModel = new VehicleMediaFormViewModel
            {
                VehicleId = selectedVehicleId ?? 0
            }
        };

        if (editId.HasValue)
        {
            var media = await mediaRepository.GetByIdAsync(editId.Value);

            if (media is not null)
            {
                page.EditModel = new VehicleMediaFormViewModel
                {
                    Id = media.Id,
                    VehicleId = media.VehicleId,
                    Name = media.Name,
                    ExistingUrl = media.Url,
                    IsPrimary = media.IsPrimary,
                };
            }
        }

        return page;
    }

    public async Task<bool> CreateAsync(
            VehicleMediaFormViewModel model)
    {
        if (model.File is null)
            return false;

        var vehicle =
            await vehicleRepository.GetByIdAsync(model.VehicleId);

        if (vehicle is null)
        {
            return false;
        }

        if (model.IsPrimary)
        {
            var existingPrimary =
                await mediaRepository
                    .GetPrimaryByVehicleIdAsync(model.VehicleId);

            if (existingPrimary is not null)
            {
                return false;
            }
        }

        string newUrl;

        try
        {
            newUrl = await mediaStorageService.SaveAsync(
                model.File,
                model.VehicleId
            );
        }
        catch (InvalidDataException)
        {
            return false;
        }

        await mediaRepository.AddAsync(new VehicleMedia
        {
            VehicleId = model.VehicleId,
            Name = model.Name.Trim(),
            Url = newUrl,
            IsPrimary = model.IsPrimary
        });

        try
        {
            await unitOfWork.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            await mediaStorageService.DeleteAsync(newUrl);
            return false;
        }
    }

    public async Task<bool> UpdateAsync(
        VehicleMediaFormViewModel model)
    {
        if (!model.Id.HasValue)
        {
            return false;
        }

        var media =
            await mediaRepository.GetByIdAsync(model.Id.Value);

        if (media is null)
        {
            return false;
        }

        var vehicle =
            await vehicleRepository.GetByIdAsync(model.VehicleId);

        if (vehicle is null)
        {
            return false;
        }

        var oldUrl = media.Url;
        var newUrl = oldUrl;
        var newFileSaved = false;

        if (model.File is not null)
        {
            try
            {
                newUrl = await mediaStorageService.SaveAsync(
                    model.File,
                    model.VehicleId);

                newFileSaved = true;
            }
            catch (InvalidDataException)
            {
                return false;
            }
        }

        media.VehicleId = model.VehicleId;
        media.Name = model.Name.Trim();
        media.Url = newUrl;

        mediaRepository.Update(media);

        try
        {
            await unitOfWork.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            if (newFileSaved)
            {
                await mediaStorageService.DeleteAsync(newUrl);
            }

            return false;
        }

        if (newFileSaved)
        {
            await mediaStorageService.DeleteAsync(oldUrl);
        }

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var media =
            await mediaRepository.GetByIdAsync(id);

        if (media is null)
        {
            return false;
        }

        var oldUrl = media.Url;

        mediaRepository.Delete(media);

        try
        {
            await unitOfWork.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return false;
        }

        await mediaStorageService.DeleteAsync(oldUrl);

        return true;
    }

    public async Task<bool> SetPrimaryAsync(int id)
    {
        var media = await mediaRepository.GetTrackedByIdAsync(id);

        if (media is null) return false;

        if (media.IsPrimary) return true;

        var currentPrimary = await mediaRepository.GetTrackedPrimaryByVehicleIdAsync(media.VehicleId);

        try
        {
            await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                if (currentPrimary is not null)
                {
                    currentPrimary.IsPrimary = false;
                    await unitOfWork.SaveChangesAsync();
                }

                media.IsPrimary = true;

                await unitOfWork.SaveChangesAsync();
            });

            return true;
        }
        catch (DbUpdateException)
        {
            return false;
        }
    }
}
