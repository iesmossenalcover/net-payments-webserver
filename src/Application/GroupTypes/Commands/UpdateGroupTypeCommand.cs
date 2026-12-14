using Application.Common;
using Domain.Services;
using Domain.Entities.People;
using FluentValidation;
using MediatR;

namespace Application.GroupTypes.Commands;

// Model we receive
public record UpdateGroupTypeCommand : CreateGroupTypeCommand, IRequest<Response<long?>>
{
    public long Id { get; set; }

    public UpdateGroupTypeCommand(long id)
    {
        Id = id;
    }
}

// Validator
public class UpdateGroupTypeCommandValidator : AbstractValidator<UpdateGroupTypeCommand>
{
    private readonly IGroupTypesRepository _groupTypesRepository;

    public UpdateGroupTypeCommandValidator(IGroupTypesRepository groupTypesRepository)
    {
        _groupTypesRepository = groupTypesRepository;

        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("El camp no pot ser buid.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("S'ha d'indicar un nom per al tipus de grup.")
            .MaximumLength(50).WithMessage("El nom no pot tenir més de 50 caràcters.")
            .MustAsync(CheckUniqueNameAsync).WithMessage("Ja existeix un tipus de grup amb aquest nom.");
    }

    private async Task<bool> CheckUniqueNameAsync(UpdateGroupTypeCommand cmd, string name, CancellationToken ct)
    {
        GroupType? existing = await _groupTypesRepository.GetByNameAsync(name.Trim(), ct);
        return existing == null || existing.Id == cmd.Id;
    }
}

public class UpdateGroupTypeCommandHandler : IRequestHandler<UpdateGroupTypeCommand, Response<long?>>
{
    private readonly IGroupTypesRepository _groupTypesRepo;

    public UpdateGroupTypeCommandHandler(IGroupTypesRepository groupTypesRepo)
    {
        _groupTypesRepo = groupTypesRepo;
    }

    public async Task<Response<long?>> Handle(UpdateGroupTypeCommand request, CancellationToken ct)
    {
        GroupType? groupType = await _groupTypesRepo.GetByIdAsync(request.Id, ct);

        if (groupType == null)
        {
            return Response<long?>.Error(ResponseCode.NotFound, "El tipus de grup no existeix.");
        }

        groupType.Name = request.Name.Trim();
        groupType.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

        await _groupTypesRepo.UpdateAsync(groupType, CancellationToken.None);

        return Response<long?>.Ok(groupType.Id);
    }
}
