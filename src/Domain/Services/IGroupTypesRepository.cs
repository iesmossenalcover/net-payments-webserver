using Domain.Entities.People;

namespace Domain.Services;

public interface IGroupTypesRepository : IRepository<GroupType>
{
    public Task<GroupType?> GetByNameAsync(string name, CancellationToken ct);
}
