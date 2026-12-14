using Application.Common.Models;
using Domain.Services;
using MediatR;

namespace Application.GroupTypes.Queries;

public record GetAllGroupTypesSelectorQuery() : IRequest<SelectorVm>;

public class GetAllGroupTypesSelectorQueryHandler : IRequestHandler<GetAllGroupTypesSelectorQuery, SelectorVm>
{
    private readonly IGroupTypesRepository _groupTypesRepository;

    public GetAllGroupTypesSelectorQueryHandler(IGroupTypesRepository groupTypesRepository)
    {
        _groupTypesRepository = groupTypesRepository;
    }

    public async Task<SelectorVm> Handle(GetAllGroupTypesSelectorQuery request, CancellationToken ct)
    {
        var options = (await _groupTypesRepository.GetAllAsync(ct))
            .OrderBy(x => x.Name)
            .Select(x => new SelectOptionVm(x.Id.ToString(), x.Name))
            .ToList();

        return new SelectorVm(options);
    }
}
