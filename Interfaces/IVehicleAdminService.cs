using ExpressVoiture.Models.Entities;
using ExpressVoiture.Models.ViewModels.Admin;

namespace ExpressVoiture.Interfaces;

public interface IVehicleAdminService
{
    Task<VehicleCreateViewModel> GetCreateModelAsync();

    Task<int?> CreateAsync(VehicleCreateViewModel model);
}
