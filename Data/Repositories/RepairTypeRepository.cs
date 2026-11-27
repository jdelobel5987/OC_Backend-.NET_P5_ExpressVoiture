using ExpressVoiture.Interfaces;
using ExpressVoiture.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpressVoiture.Data.Repositories
{
    public class RepairTypeRepository(
        ApplicationDbContext context)
        : Repository<RepairType>(context), IRepairTypeRepository
    {
        public async Task<IEnumerable<RepairType>>
            GetAllOrderedAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .OrderBy(repairType => repairType.Name)
                .ToListAsync();
        }

        public async Task<bool> NameExistsAsync(
            string name,
            int? excludedId = null)
        {
            var query = _dbSet
                .Where(repairType =>
                    repairType.Name == name.Trim());

            if (excludedId.HasValue)
            {
                query = query.Where(repairType =>
                    repairType.Id != excludedId.Value);
            }

            return await query.AnyAsync();
        }
    }
}