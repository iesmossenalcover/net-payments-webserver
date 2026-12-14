using Domain.Entities.People;

namespace Domain.Services;

public interface IGroupsRepository : IRepository<Group>
{
    public Task<IEnumerable<Group>> GetGroupsByNameAsync(IEnumerable<string> names, CancellationToken ct);
    public Task<IEnumerable<Group>> GetAllWithTypeAsync(CancellationToken ct);
    public Task<bool> AnyByGroupTypeIdAsync(long groupTypeId, CancellationToken ct);

}