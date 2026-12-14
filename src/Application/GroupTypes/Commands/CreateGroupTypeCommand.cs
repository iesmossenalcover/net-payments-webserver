using Application.Common;
using Domain.Services;
using Domain.Entities.People;
using FluentValidation;
using MediatR;

namespace Application.GroupTypes.Commands;

// Model we receive
public record CreateGroupTypeCommand : IRequest<Response<long?>>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

// Validator
public class CreateGroupTypeCommandValidator : AbstractValidator<CreateGroupTypeCommand>
{
    private readonly IGroupTypesRepository _groupTypesRepository;

    public CreateGroupTypeCommandValidator(IGroupTypesRepository groupTypesRepository)
    {
        _groupTypesRepository = groupTypesRepository;

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("S'ha d'indicar un nom per al tipus de grup.")
            .MaximumLength(50).WithMessage("El nom no pot tenir més de 50 caràcters.")
            .MustAsync(CheckUniqueNameAsync).WithMessage("Ja existeix un tipus de grup amb aquest nom.");
    }

    private async Task<bool> CheckUniqueNameAsync(CreateGroupTypeCommand cmd, string name, CancellationToken ct)
    {
        return await _groupTypesRepository.GetByNameAsync(name.Trim(), ct) == null;
    }
}

// Handler
public class CreateGroupTypeCommandHandler : IRequestHandler<CreateGroupTypeCommand, Response<long?>>
{
    private readonly IGroupTypesRepository _groupTypesRepo;

    public CreateGroupTypeCommandHandler(IGroupTypesRepository groupTypesRepo)
    {
        _groupTypesRepo = groupTypesRepo;
    }

    public async Task<Response<long?>> Handle(CreateGroupTypeCommand request, CancellationToken ct)
    {
        GroupType groupType = new GroupType()
        {
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Created = DateTimeOffset.UtcNow
        };

        await _groupTypesRepo.InsertAsync(groupType, CancellationToken.None);

        return Response<long?>.Ok(groupType.Id);
    }
}
