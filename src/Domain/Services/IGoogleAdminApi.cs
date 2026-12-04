using Application.Common.Models;

namespace Domain.Services;

public interface IGoogleAdminApi
{
    public Task<GoogleApiResult<IEnumerable<string>>> GetUserClaims(string email, CancellationToken ct);
    public Task<GoogleApiResult<int>> SetSuspendByOU(string ouPath, bool suspend, bool exactOu);
    public Task<GoogleApiResult<bool>> UserExists(string email);
    public Task<GoogleApiResult<bool>> SetPassword(string email, string password, bool changePasswordNexLogin = true);
    public Task<GoogleApiResult<bool>> MoveUserToOU(string email, string ouPath);
    public Task<GoogleApiResult<bool>> SetUserStatus(string email, bool active);
    public Task<GoogleApiResult<IEnumerable<string>>> GetAllUsers(string ouPath);
    public Task<GoogleApiResult<bool>> AddUserToGroup(string email, string group);
    /// <summary>Grups dels quals el correu és membre directe (no els heretats a través d'un altre grup).</summary>
    public Task<GoogleApiResult<IEnumerable<GoogleGroup>>> GetUserDirectGroups(string email, CancellationToken ct);
    public Task<GoogleApiResult<int>> ClearGroupMembers(string group);
    public Task<GoogleApiResult<bool>> RemoveUserFromGroup(string email, string group);
    public Task<GoogleApiResult<bool>> CreateUser(
        string email,
        string firstName,
        string lastName,
        string password,
        string ouPath,
        bool changePasswordNexLogin = true
    );

    public Task<GoogleApiResult<string>> CreateCalendarEvent(
        string calendarId,
        string summary,
        string description,
        string? location,
        DateTimeOffset start,
        DateTimeOffset end
    );

    public Task<GoogleApiResult<bool>> UpdateCalendarEvent(
        string calendarId,
        string eventId,
        string summary,
        string description,
        string? location,
        DateTimeOffset start,
        DateTimeOffset end
    );

    public Task<GoogleApiResult<bool>> DeleteCalendarEvent(
        string calendarId,
        string eventId
    );

    public Task<GoogleApiResult<string>> SendHtmlEmail(
        string to,
        string subject,
        string htmlBody,
        CancellationToken ct
    );

}