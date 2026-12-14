using Domain.Services;
using Domain.Entities.People;
using MediatR;

namespace Application.GroupTypes.Queries;

# region ViewModels
public record GroupTypeRowVm(long Id, string Name, string? Description, int Groups);
#endregion

public record ListGroupTypesQuery() : IRequest<IEnumerable<GroupTypeRowVm>>;

public class ListGroupTypesQueryHandler : IRequestHandler<ListGroupTypesQuery, IEnumerable<GroupTypeRowVm>>
{
    # region IOC
    private readonly IGroupTypesRepository _groupTypesRepository;
    private readonly IGroupsRepository _groupsRepository;

    public ListGroupTypesQueryHandler(IGroupTypesRepository groupTypesRepository, IGroupsRepository groupsRepository)
    {
        _groupTypesRepository = groupTypesRepository;
        _groupsRepository = groupsRepository;
    }
    #endregion

    public async Task<IEnumerable<GroupTypeRowVm>> Handle(ListGroupTypesQuery request, CancellationToken ct)
    {
        IEnumerable<GroupType> groupTypes = await _groupTypesRepository.GetAllAsync(ct);
        // Nombre de grups de cada tipus (hi ha pocs grups: es compten en memòria).
        Dictionary<long, int> groupsByType = (await _groupsRepository.GetAllAsync(ct))
            .Where(x => x.GroupTypeId.HasValue)
            .GroupBy(x => x.GroupTypeId!.Value)
            .ToDictionary(x => x.Key, x => x.Count());

        return groupTypes
            .Select(x => new GroupTypeRowVm(x.Id, x.Name, x.Description, groupsByType.GetValueOrDefault(x.Id)))
            .OrderBy(x => x.Name);
    }
}
