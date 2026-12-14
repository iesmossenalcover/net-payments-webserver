using Application.Common;
using Domain.Services;
using Domain.Entities.People;
using MediatR;

namespace Application.GroupTypes.Queries;

# region ViewModels
public record GroupTypeVm(long Id, string Name, string Description);
#endregion

public record GetGroupTypeByIdQuery(long Id) : IRequest<Response<GroupTypeVm>>;

public class GetGroupTypeByIdQueryHandler : IRequestHandler<GetGroupTypeByIdQuery, Response<GroupTypeVm>>
{
    #region IOC
    private readonly IGroupTypesRepository _groupTypesRepository;

    public GetGroupTypeByIdQueryHandler(IGroupTypesRepository groupTypesRepository)
    {
        _groupTypesRepository = groupTypesRepository;
    }
    #endregion

    public async Task<Response<GroupTypeVm>> Handle(GetGroupTypeByIdQuery request, CancellationToken ct)
    {
        GroupType? groupType = await _groupTypesRepository.GetByIdAsync(request.Id, ct);
        if (groupType == null) return Response<GroupTypeVm>.Error(ResponseCode.NotFound, "El tipus de grup no existeix.");

        return Response<GroupTypeVm>.Ok(new GroupTypeVm(groupType.Id, groupType.Name, groupType.Description ?? ""));
    }
}
