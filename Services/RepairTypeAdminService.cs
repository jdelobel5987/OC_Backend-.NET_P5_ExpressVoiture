using ExpressVoiture.Interfaces;
using ExpressVoiture.Models.Entities;
using ExpressVoiture.Models.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace ExpressVoiture.Services
{
    public class RepairTypeAdminService(
        IRepairTypeRepository repairTypeRepository,
        IUnitOfWork unitOfWork)
        : IRepairTypeAdminService
    {
        public async Task<RepairTypeIndexViewModel>
            GetIndexModelAsync(int? editId = null)
        {
            var repairTypes =
                await repairTypeRepository.GetAllOrderedAsync();

            var page = new RepairTypeIndexViewModel
            {
                RepairTypes =
                [
                    .. repairTypes.Select(repairType =>
                        new RepairTypeListItemViewModel
                        {
                            Id = repairType.Id,
                            Name = repairType.Name
                        })
                ]
            };

            if (editId.HasValue)
            {
                var repairType =
                    await repairTypeRepository
                        .GetByIdAsync(editId.Value);

                if (repairType is not null)
                {
                    page.EditModel =
                        new RepairTypeFormViewModel
                        {
                            Id = repairType.Id,
                            Name = repairType.Name
                        };
                }
            }

            return page;
        }

        public async Task<bool> CreateAsync(
            RepairTypeFormViewModel model)
        {
            var name = model.Name.Trim();

            if (await repairTypeRepository.NameExistsAsync(name))
            {
                return false;
            }

            await repairTypeRepository.AddAsync(new RepairType
            {
                Name = name
            });

            try
            {
                await unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(
            RepairTypeFormViewModel model)
        {
            if (!model.Id.HasValue)
            {
                return false;
            }

            var repairType =
                await repairTypeRepository
                    .GetByIdAsync(model.Id.Value);

            if (repairType is null)
            {
                return false;
            }

            var name = model.Name.Trim();

            if (await repairTypeRepository.NameExistsAsync(
                    name,
                    repairType.Id))
            {
                return false;
            }

            repairType.Name = name;

            repairTypeRepository.Update(repairType);

            try
            {
                await unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var repairType =
                await repairTypeRepository.GetByIdAsync(id);

            if (repairType is null)
            {
                return false;
            }

            repairTypeRepository.Delete(repairType);

            try
            {
                await unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }
    }
}