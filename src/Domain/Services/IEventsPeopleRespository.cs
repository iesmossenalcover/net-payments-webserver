using System.Collections;
using Domain.Entities.Events;

namespace Domain.Services;

public interface IEventsPeopleRespository : IRepository<EventPerson>
{
    Task<EventPerson?> GetWithRelationsByIdAsync(long id, CancellationToken ct);
    Task<IEnumerable<EventPerson>> GetWithRelationsByIdsAsync(IEnumerable<long> ids, CancellationToken ct);
    Task<IEnumerable<EventPerson>> GetAllByCourseId(long courseId, CancellationToken ct);
    Task<IEnumerable<EventPerson>> GetAllByOrderId(long orderId, CancellationToken ct);
    Task<IEnumerable<EventPerson>> GetAllByEventIdAsync(long eventId, CancellationToken ct);
    /// <summary>Totes les inscripcions de diversos esdeveniments en una sola consulta, amb la persona, l'esdeveniment i l'ordre.</summary>
    Task<IEnumerable<EventPerson>> GetAllWithRelationsByEventIdsAsync(IEnumerable<long> eventIds, CancellationToken ct);
    Task<long> GetPaidPlacesByEventIdAsync(long eventId, CancellationToken ct);
    Task<IEnumerable<EventPerson>> GetAllByPersonAndCourse(long personId, long courseId, CancellationToken ct);
    Task<IEnumerable<EventPerson>> GetAllByPersonId(long personId, bool onlyPaid, CancellationToken ct);
}