using Application.Common;
using Application.Common.Models;
using Application.GroupTypes.Commands;
using Application.GroupTypes.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebServer.Handlers;

public class GroupTypes
{
    public static async Task<SelectorVm> GetGroupTypesSelector(IMediator mediator)
    {
        return await mediator.Send(new GetAllGroupTypesSelectorQuery());
    }

    public static async Task<IEnumerable<GroupTypeRowVm>> ListGroupTypes(IMediator mediator)
    {
        return await mediator.Send(new ListGroupTypesQuery());
    }

    public static async Task<Response<GroupTypeVm>> GetGroupType(long id, IMediator mediator)
    {
        return await mediator.Send(new GetGroupTypeByIdQuery(id));
    }

    public static async Task<Response<long?>> CreateGroupType(
        IMediator mediator,
        [FromBody] CreateGroupTypeCommand cmd)
    {
        return await mediator.Send(cmd);
    }

    public static async Task<Response<long?>> UpdateGroupType(
        long id,
        IMediator mediator,
        [FromBody] UpdateGroupTypeCommand cmd)
    {
        cmd.Id = id;
        return await mediator.Send(cmd);
    }

    public static async Task<Response<long?>> DeleteGroupType(IMediator mediator, long id)
    {
        return await mediator.Send(new DeleteGroupTypeCommand(id));
    }
}
