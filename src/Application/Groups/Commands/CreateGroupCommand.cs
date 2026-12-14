using Application.Common;
using Domain.Services;
using Domain.Entities.People;
using FluentValidation;
using MediatR;

namespace Application.Groups.Commands;

// Model we receive
public record CreateGroupCommand : IRequest<Response<long?>>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    // Tipus del grup (opcional).
    public long? GroupTypeId { get; set; }
}

// Validator
public class CreateGroupCommandValidator : AbstractValidator<CreateGroupCommand>
{
    private readonly IGroupsRepository _groupsRepository;
    private readonly IGroupTypesRepository _groupTypesRepository;

    public CreateGroupCommandValidator(IGroupsRepository groupsRepository, IGroupTypesRepository groupTypesRepository)
    {
        _groupsRepository = groupsRepository;
        _groupTypesRepository = groupTypesRepository;

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("S'ha d'indicar un nom pe grup.")
            .MustAsync(CheckUniqueNameAsync).WithMessage("Ja existeix un grup amb aquest nom");

        RuleFor(x => x.GroupTypeId)
            .MustAsync(CheckGroupTypeExistsAsync).WithMessage("El tipus de grup no existeix.");
    }

    private async Task<bool> CheckGroupTypeExistsAsync(long? groupTypeId, CancellationToken ct)
    {
        return !groupTypeId.HasValue || await _groupTypesRepository.GetByIdAsync(groupTypeId.Value, ct) != null;
    }

    private async Task<bool> CheckUniqueNameAsync(CreateGroupCommand cmd, string name, CancellationToken ct)
    {
        IEnumerable<Group> groups = await _groupsRepository.GetGroupsByNameAsync(new string[] { name }, ct);
        return !groups.Any();
    }
}

// Handler
public class CreateGroupCommandHandler : IRequestHandler<CreateGroupCommand, Response<long?>>
{

    private readonly IGroupsRepository _groupsRepo;

    public CreateGroupCommandHandler(
        IGroupsRepository groupsRepo
    )
    {
        _groupsRepo = groupsRepo;
    }

    public async Task<Response<long?>> Handle(CreateGroupCommand request, CancellationToken ct)
    {

        Group g = new Group()
        {
            Name = request.Name,
            Description = request.Description,
            GroupTypeId = request.GroupTypeId,
            Created = DateTimeOffset.UtcNow
        };

        await _groupsRepo.InsertAsync(g, CancellationToken.None);

        return Response<long?>.Ok(g.Id);
    }
}