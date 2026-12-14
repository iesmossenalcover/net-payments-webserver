using Application.Common;
using Domain.Services;
using Domain.Entities.People;
using MediatR;

namespace Application.GroupTypes.Commands;

public record DeleteGroupTypeCommand(long Id) : IRequest<Response<long?>>;

public class DeleteGroupTypeCommandHandler : IRequestHandler<DeleteGroupTypeCommand, Response<long?>>
{
    #region IOC
    private readonly IGroupTypesRepository _groupTypesRepo;
    private readonly IGroupsRepository _groupsRepo;

    public DeleteGroupTypeCommandHandler(IGroupTypesRepository groupTypesRepo, IGroupsRepository groupsRepo)
    {
        _groupTypesRepo = groupTypesRepo;
        _groupsRepo = groupsRepo;
    }
    #endregion

    public async Task<Response<long?>> Handle(DeleteGroupTypeCommand request, CancellationToken ct)
    {
        GroupType? groupType = await _groupTypesRepo.GetByIdAsync(request.Id, ct);

        if (groupType == null) return Response<long?>.Error(ResponseCode.BadRequest, "El tipus de grup no existeix.");

        if (await _groupsRepo.AnyByGroupTypeIdAsync(groupType.Id, ct))
        {
            return Response<long?>.Error(ResponseCode.BadRequest, "No es pot eliminar el tipus perquè té grups assignats.");
        }

        try
        {
            await _groupTypesRepo.DeleteAsync(groupType, CancellationToken.None);
        }
        catch (Exception)
        {
            return Response<long?>.Error(ResponseCode.BadRequest, "No es pot eliminar el tipus de grup.");
        }

        return Response<long?>.Ok(groupType.Id);
    }
}
