using Domain.Entities.People;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repos;

public class GroupTypesRepository : Repository<GroupType>, Domain.Services.IGroupTypesRepository
{
    public GroupTypesRepository(AppDbContext dbContext) : base(dbContext, dbContext.GroupTypes) { }

    public async Task<GroupType?> GetByNameAsync(string name, CancellationToken ct)
    {
        return await _dbSet.FirstOrDefaultAsync(x => x.Name == name, ct);
    }
}
