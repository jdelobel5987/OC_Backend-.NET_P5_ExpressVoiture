using ExpressVoiture.Models.ViewModels.Admin;

namespace ExpressVoiture.Interfaces
{
    public interface IRepairTypeAdminService
    {
        Task<RepairTypeIndexViewModel>
            GetIndexModelAsync(int? editId = null);

        Task<bool> CreateAsync(
            RepairTypeFormViewModel model);

        Task<bool> UpdateAsync(
            RepairTypeFormViewModel model);

        Task<bool> DeleteAsync(int id);
    }
}