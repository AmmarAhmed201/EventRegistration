using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace EventRegistration.Events;

public class EventManager : DomainService
{
    private readonly IEventRepository _eventRepository;
    private readonly IRepository<EventRegistration, Guid> _registrationRepository;

    public EventManager(
        IEventRepository eventRepository,
        IRepository<EventRegistration, Guid> registrationRepository)
    {
        _eventRepository = eventRepository;
        _registrationRepository = registrationRepository;
    }

    public async Task<Event> CreateAsync(
        string nameEn,
        string nameAr,
        bool isOnline,
        DateTime startDate,
        DateTime endDate,
        Guid organizerId,
        int? capacity = null,
        string? link = null,
        string? location = null,
        bool isActive = true)
    {
        var @event = new Event(
            GuidGenerator.Create(),
            nameEn,
            nameAr,
            isOnline,
            startDate,
            endDate,
            organizerId,
            capacity,
            link,
            location,
            isActive);

        return await _eventRepository.InsertAsync(@event);
    }

    public async Task<Event> UpdateAsync(
        Event @event,
        Guid currentUserId,
        string nameEn,
        string nameAr,
        bool isOnline,
        DateTime startDate,
        DateTime endDate,
        int? capacity,
        string? link,
        string? location,
        bool isActive)
    {
        ValidateOwnership(@event, currentUserId);

        @event.Update(nameEn, nameAr, isOnline, startDate, endDate, capacity, link, location, isActive);
        return await _eventRepository.UpdateAsync(@event);
    }

    public void ValidateOwnership(Event @event, Guid currentUserId)
    {
        if (@event.OrganizerId != currentUserId)
        {
            throw new BusinessException(EventRegistrationDomainErrorCodes.NotEventOwner);
        }
    }

    public async Task<EventRegistration> RegisterAsync(Guid eventId, Guid userId)
    {
        var @event = await _eventRepository.GetAsync(eventId);

        if (!@event.IsActive)
        {
            throw new BusinessException(EventRegistrationDomainErrorCodes.EventNotActive);
        }

        var existingRegistration = await _registrationRepository.FirstOrDefaultAsync(
            r => r.EventId == eventId && r.UserId == userId);

        if (existingRegistration != null)
        {
            throw new BusinessException(EventRegistrationDomainErrorCodes.AlreadyRegistered);
        }

        if (!@event.IsOnline && @event.Capacity.HasValue)
        {
            var currentCount = await _registrationRepository.CountAsync(r => r.EventId == eventId);
            if (currentCount >= @event.Capacity.Value)
            {
                throw new BusinessException(EventRegistrationDomainErrorCodes.EventAtCapacity);
            }
        }

        var registration = new EventRegistration(GuidGenerator.Create(), eventId, userId);
        return await _registrationRepository.InsertAsync(registration);
    }

    public async Task CancelRegistrationAsync(Guid registrationId, Guid userId)
    {
        var registration = await _registrationRepository.GetAsync(registrationId);

        if (registration.UserId != userId)
        {
            throw new BusinessException(EventRegistrationDomainErrorCodes.NotRegistrationOwner);
        }

        var @event = await _eventRepository.GetAsync(registration.EventId);

        if (@event.StartDate <= Clock.Now.AddHours(1))
        {
            throw new BusinessException(EventRegistrationDomainErrorCodes.CancellationDeadlinePassed);
        }

        await _registrationRepository.DeleteAsync(registration);
    }
}
