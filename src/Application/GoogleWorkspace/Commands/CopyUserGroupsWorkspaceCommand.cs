using Application.Common;
using Application.Common.Models;
using Domain.Services;
using FluentValidation;
using MediatR;

namespace Application.GoogleWorkspace.Commands;

public enum CopyGroupStatus
{
    // Previsualització: s'hi afegirà.
    ToAdd = 0,
    Added = 1,
    AlreadyMember = 2,
    Error = 3,
}

public record CopyGroupResultVm(string GroupEmail, string GroupName, CopyGroupStatus Status, string? Error);

public record CopyUserGroupsWorkspaceVm(string SourceEmail, string TargetEmail, IEnumerable<CopyGroupResultVm> Groups);

/// <summary>
/// Copia a TargetEmail els grups de Google dels quals SourceEmail és membre directe (no els heretats a través
/// d'un altre grup). S'hi afegeix com a membre (MEMBER), no es copia el rol. No es treu de cap grup.
/// Amb DryRun només calcula què es faria.
/// </summary>
public record CopyUserGroupsWorkspaceCommand(string SourceEmail, string TargetEmail, bool DryRun) : IRequest<Response<CopyUserGroupsWorkspaceVm?>>;

public class CopyUserGroupsWorkspaceCommandValidator : AbstractValidator<CopyUserGroupsWorkspaceCommand>
{
    public CopyUserGroupsWorkspaceCommandValidator()
    {
        RuleFor(x => x.SourceEmail).NotEmpty().WithMessage("S'ha d'indicar el correu d'origen.")
            .EmailAddress().WithMessage("El correu d'origen no és vàlid.");
        RuleFor(x => x.TargetEmail).NotEmpty().WithMessage("S'ha d'indicar el correu de destí.")
            .EmailAddress().WithMessage("El correu de destí no és vàlid.");
        RuleFor(x => x.TargetEmail)
            .Must((cmd, target) => !string.Equals(cmd.SourceEmail?.Trim(), target?.Trim(), StringComparison.OrdinalIgnoreCase))
            .WithMessage("Els dos correus han de ser diferents.");
    }
}

public class CopyUserGroupsWorkspaceCommandHandler : IRequestHandler<CopyUserGroupsWorkspaceCommand, Response<CopyUserGroupsWorkspaceVm?>>
{
    #region IOC
    private readonly IGoogleAdminApi _googleAdminApi;

    public CopyUserGroupsWorkspaceCommandHandler(IGoogleAdminApi googleAdminApi)
    {
        _googleAdminApi = googleAdminApi;
    }
    #endregion

    public async Task<Response<CopyUserGroupsWorkspaceVm?>> Handle(CopyUserGroupsWorkspaceCommand request, CancellationToken ct)
    {
        string source = request.SourceEmail.Trim().ToLowerInvariant();
        string target = request.TargetEmail.Trim().ToLowerInvariant();

        var targetExists = await _googleAdminApi.UserExists(target);
        if (!targetExists.Success || !targetExists.Data)
        {
            return Response<CopyUserGroupsWorkspaceVm?>.Error(ResponseCode.BadRequest, "targetEmail", $"No existeix l'usuari {target} a Google Workspace.");
        }

        var sourceGroups = await _googleAdminApi.GetUserDirectGroups(source, ct);
        if (!sourceGroups.Success || sourceGroups.Data == null)
        {
            return Response<CopyUserGroupsWorkspaceVm?>.Error(ResponseCode.BadRequest, "sourceEmail", $"No s'han pogut llegir els grups de {source}: {sourceGroups.ErrorMessage}");
        }

        var targetGroups = await _googleAdminApi.GetUserDirectGroups(target, ct);
        if (!targetGroups.Success || targetGroups.Data == null)
        {
            return Response<CopyUserGroupsWorkspaceVm?>.Error(ResponseCode.BadRequest, "targetEmail", $"No s'han pogut llegir els grups de {target}: {targetGroups.ErrorMessage}");
        }

        var alreadyIn = targetGroups.Data.Select(g => g.Email.ToLowerInvariant()).ToHashSet();
        var results = new List<CopyGroupResultVm>();

        foreach (GoogleGroup g in sourceGroups.Data)
        {
            if (alreadyIn.Contains(g.Email.ToLowerInvariant()))
            {
                results.Add(new CopyGroupResultVm(g.Email, g.Name, CopyGroupStatus.AlreadyMember, null));
                continue;
            }

            if (request.DryRun)
            {
                results.Add(new CopyGroupResultVm(g.Email, g.Name, CopyGroupStatus.ToAdd, null));
                continue;
            }

            // Si mentrestant ja hi era, AddUserToGroup també ho dona per bo (409).
            var added = await _googleAdminApi.AddUserToGroup(target, g.Email);
            results.Add(added.Success
                ? new CopyGroupResultVm(g.Email, g.Name, CopyGroupStatus.Added, null)
                : new CopyGroupResultVm(g.Email, g.Name, CopyGroupStatus.Error, added.ErrorMessage));
        }

        return Response<CopyUserGroupsWorkspaceVm?>.Ok(new CopyUserGroupsWorkspaceVm(source, target, results));
    }
}
