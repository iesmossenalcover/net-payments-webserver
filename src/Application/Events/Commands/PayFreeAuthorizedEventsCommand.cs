using Application.Common;
using Domain.Behaviours;
using Domain.Entities.Events;
using Domain.Entities.People;
using Domain.Services;
using MediatR;

namespace Application.Events.Commands;

/// <summary>Un alumne que ha passat de no pagat a pagat.</summary>
public record PaidFreeEventPersonVm(string EventCode, string EventName, string PersonName, string DocumentId, string? GroupName);

/// <summary>Un esdeveniment on no s'ha marcat ningú (p. ex. perquè no hi ha places per a tots).</summary>
public record SkippedFreeEventVm(string EventCode, string EventName, string Reason);

/// <param name="EventsReviewed">Esdeveniments gratuïts de sortida a peu o amb transport del curs actual.</param>
public record PayFreeAuthorizedEventsVm(
    int EventsReviewed,
    IEnumerable<PaidFreeEventPersonVm> Paid,
    IEnumerable<SkippedFreeEventVm> SkippedEvents);

/// <summary>
/// Utilitat: als esdeveniments gratuïts (preu 0 i preu AMIPA 0) de sortida a peu o amb transport del curs actual,
/// marca com a pagats els alumnes pendents que tenen l'autorització corresponent. És el mateix criteri que el botó
/// de marcar autoritzats com a pagats de cada esdeveniment, però de cop: es carrega tot amb poques consultes i es
/// desa en una sola transacció (o queda tot fet o no queda res). Retorna el detall per poder-ne descarregar el resum.
/// Amb DryRun només calcula què es faria (previsualització), sense canviar res.
/// </summary>
public record PayFreeAuthorizedEventsCommand(bool DryRun) : IRequest<Response<PayFreeAuthorizedEventsVm>>;

public class PayFreeAuthorizedEventsCommandHandler : IRequestHandler<PayFreeAuthorizedEventsCommand, Response<PayFreeAuthorizedEventsVm>>
{
    #region IOC
    private readonly IEventsRespository _eventsRepository;
    private readonly IEventsPeopleRespository _eventsPeopleRepository;
    private readonly IPersonGroupCourseRepository _personGroupCourseRepository;
    private readonly ICoursesRepository _coursesRepository;
    private readonly EventPersonBehaviours _eventPersonBehaviours;
    private readonly IUnitOfWork _unitOfWork;

    public PayFreeAuthorizedEventsCommandHandler(IEventsRespository eventsRepository,
        IEventsPeopleRespository eventsPeopleRepository, IPersonGroupCourseRepository personGroupCourseRepository,
        ICoursesRepository coursesRepository, EventPersonBehaviours eventPersonBehaviours, IUnitOfWork unitOfWork)
    {
        _eventsRepository = eventsRepository;
        _eventsPeopleRepository = eventsPeopleRepository;
        _personGroupCourseRepository = personGroupCourseRepository;
        _coursesRepository = coursesRepository;
        _eventPersonBehaviours = eventPersonBehaviours;
        _unitOfWork = unitOfWork;
    }
    #endregion

    public async Task<Response<PayFreeAuthorizedEventsVm>> Handle(PayFreeAuthorizedEventsCommand request, CancellationToken ct)
    {
        Course course = await _coursesRepository.GetCurrentCoursAsync(ct);

        var events = (await _eventsRepository.GetAllEventsByCourseIdAsync(course.Id, ct))
            .Where(e => e.Price == 0 && e.AmipaPrice == 0 && (e.Type == EventType.Walking || e.Type == EventType.Transport))
            .OrderBy(e => e.Date)
            .ToList();
        if (events.Count == 0)
        {
            return Response<PayFreeAuthorizedEventsVm>.Ok(new PayFreeAuthorizedEventsVm(0, [], []));
        }

        // 1 consulta: totes les inscripcions d'aquests esdeveniments (les pagades calen per comptar places).
        List<EventPerson> inscriptions = (await _eventsPeopleRepository.GetAllWithRelationsByEventIdsAsync(events.Select(e => e.Id), ct)).ToList();

        // 1 consulta: grup i autoritzacions del curs de tots els alumnes pendents.
        List<long> unpaidPersonIds = inscriptions.Where(x => !x.Paid).Select(x => x.PersonId).Distinct().ToList();
        IDictionary<long, PersonGroupCourse> pgcs = unpaidPersonIds.Count == 0
            ? new Dictionary<long, PersonGroupCourse>()
            : (await _personGroupCourseRepository.GetPeopleGroupByPeopleIdsAndCourseIdAsync(course.Id, unpaidPersonIds, ct))
                .GroupBy(x => x.PersonId)
                .ToDictionary(x => x.Key, x => x.First());

        var toPay = new List<EventPerson>();
        var skipped = new List<SkippedFreeEventVm>();
        ILookup<long, EventPerson> byEvent = inscriptions.ToLookup(x => x.EventId);

        foreach (Event e in events)
        {
            List<EventPerson> all = byEvent[e.Id].ToList();
            List<EventPerson> authorizedAndNotPaid = all
                .Where(x => !x.Paid && pgcs.TryGetValue(x.PersonId, out var pgc) && pgc.IsAuthorizedFor(e))
                .ToList();
            if (authorizedAndNotPaid.Count == 0) continue;

            // Mateix criteri que el pagament massiu d'un esdeveniment: o caben tots o no se'n marca cap.
            if (e.MaxCapacity.HasValue)
            {
                long paidPlaces = all.Where(x => x.Paid).Sum(x => (long)x.Quantity);
                long free = Math.Max(0, (long)e.MaxCapacity.Value - paidPlaces);
                if (authorizedAndNotPaid.Count > free)
                {
                    skipped.Add(new SkippedFreeEventVm(e.Code, e.Name,
                        $"No hi ha places per a tots: queden {free} places lliures i hi ha {authorizedAndNotPaid.Count} alumnes autoritzats pendents."));
                    continue;
                }
            }

            toPay.AddRange(authorizedAndNotPaid);
        }

        // A la previsualització no es toca res: ni les entitats carregades ni la bbdd.
        if (toPay.Count > 0 && !request.DryRun)
        {
            foreach (var ep in toPay)
            {
                // Com al pagament manual: sense ordre de TPV associada i una sola unitat.
                ep.PaidOrder = null;
                ep.PaidOrderId = null;
                ep.Quantity = 1;
            }

            // Una sola transacció per a tot: com a màxim dues escriptures (event_person i person_group_course).
            await _unitOfWork.ExecuteInTransactionAsync(
                token => _eventPersonBehaviours.PayEventsForPeople(toPay.Select(x => (x, pgcs[x.PersonId])), token),
                ct);
        }

        var paid = toPay
            .OrderBy(x => x.Event.Date).ThenBy(x => x.Event.Name)
            .ThenBy(x => x.Person.Surname1).ThenBy(x => x.Person.Surname2).ThenBy(x => x.Person.Name)
            .Select(x => new PaidFreeEventPersonVm(x.Event.Code, x.Event.Name, x.Person.FormalFullName, x.Person.DocumentId, pgcs[x.PersonId].Group?.Name))
            .ToList();

        return Response<PayFreeAuthorizedEventsVm>.Ok(new PayFreeAuthorizedEventsVm(events.Count, paid, skipped));
    }
}
