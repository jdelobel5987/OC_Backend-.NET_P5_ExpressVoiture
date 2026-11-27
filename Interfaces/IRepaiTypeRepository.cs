using ExpressVoiture.Models.Entities;

namespace ExpressVoiture.Interfaces
{
    public interface IRepairTypeRepository : IRepository<RepairType>
    {
        Task<IEnumerable<RepairType>> GetAllOrderedAsync();

        Task<bool> NameExistsAsync(
            string name,
            int? excludedId = null);
    }
}