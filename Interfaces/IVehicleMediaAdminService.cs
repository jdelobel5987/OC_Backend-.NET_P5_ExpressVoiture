using ExpressVoiture.Models.ViewModels.Admin;

namespace ExpressVoiture.Interfaces;

public interface IVehicleMediaAdminService
{
    Task<VehicleMediaIndexViewModel> GetIndexModelAsync(
        int? selectedVehicleId = null, 
        int? editId = null);

    Task<bool> CreateAsync(VehicleMediaFormViewModel model);

    Task<bool> UpdateAsync(VehicleMediaFormViewModel model);

    Task<bool> DeleteAsync(int id);

    Task<bool> SetPrimaryAsync(int id);
}
