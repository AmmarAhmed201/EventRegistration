using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using EventRegistration.Permissions;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace EventRegistration.Events;

[Authorize]
public class EventAppService : ApplicationService, IEventAppService
{
    private readonly IEventRepository _eventRepository;
    private readonly IRepository<EventRegistration, Guid> _registrationRepository;
    private readonly EventManager _eventManager;
    private readonly IRepository<IdentityUser, Guid> _userRepository;

    public EventAppService(
        IEventRepository eventRepository,
        IRepository<EventRegistration, Guid> registrationRepository,
        EventManager eventManager,
        IRepository<IdentityUser, Guid> userRepository)
    {
        _eventRepository = eventRepository;
        _registrationRepository = registrationRepository;
        _eventManager = eventManager;
        _userRepository = userRepository;
    }

    public async Task<EventDto> GetAsync(Guid id)
    {
        var @event = await _eventRepository.GetAsync(id);
        return await MapToEventDtoAsync(@event);
    }

    public async Task<PagedResultDto<EventDto>> GetListAsync(GetEventListDto input)
    {
        var currentUserId = CurrentUser.Id;

        Guid? filterUserId = input.MyEventsOnly ? currentUserId : null;

        var events = await _eventRepository.GetListAsync(
            currentUserId,
            input.Filter,
            input.IsActive,
            input.IsOnline,
            input.SkipCount,
            input.MaxResultCount,
            input.Sorting);

        var totalCount = await _eventRepository.GetCountAsync(
            currentUserId,
            input.Filter,
            input.IsActive,
            input.IsOnline);

        var eventDtos = new List<EventDto>();
        foreach (var @event in events)
        {
            if (input.MyEventsOnly && @event.OrganizerId != currentUserId)
            {
                continue;
            }
            eventDtos.Add(await MapToEventDtoAsync(@event));
        }

        return new PagedResultDto<EventDto>(totalCount, eventDtos);
    }

    [Authorize(EventRegistrationPermissions.Events.Create)]
    public async Task<EventDto> CreateAsync(CreateEventDto input)
    {
        var @event = await _eventManager.CreateAsync(
            input.NameEn,
            input.NameAr,
            input.IsOnline,
            input.StartDate,
            input.EndDate,
            CurrentUser.GetId(),
            input.Capacity,
            input.Link,
            input.Location,
            input.IsActive);

        return await MapToEventDtoAsync(@event);
    }

    [Authorize(EventRegistrationPermissions.Events.Edit)]
    public async Task<EventDto> UpdateAsync(Guid id, UpdateEventDto input)
    {
        var @event = await _eventRepository.GetAsync(id);

        @event = await _eventManager.UpdateAsync(
            @event,
            CurrentUser.GetId(),
            input.NameEn,
            input.NameAr,
            input.IsOnline,
            input.StartDate,
            input.EndDate,
            input.Capacity,
            input.Link,
            input.Location,
            input.IsActive);

        return await MapToEventDtoAsync(@event);
    }

    [Authorize(EventRegistrationPermissions.Events.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var @event = await _eventRepository.GetAsync(id);
        _eventManager.ValidateOwnership(@event, CurrentUser.GetId());
        await _eventRepository.DeleteAsync(@event);
    }

    private async Task<EventDto> MapToEventDtoAsync(Event @event)
    {
        var registrationCount = await _registrationRepository.CountAsync(r => r.EventId == @event.Id);
        var currentUserRegistration = CurrentUser.Id.HasValue
            ? await _registrationRepository.FirstOrDefaultAsync(r => r.EventId == @event.Id && r.UserId == CurrentUser.Id.Value)
            : null;

        var organizer = await _userRepository.FindAsync(@event.OrganizerId);

        return new EventDto
        {
            Id = @event.Id,
            NameEn = @event.NameEn,
            NameAr = @event.NameAr,
            Capacity = @event.Capacity,
            IsOnline = @event.IsOnline,
            StartDate = @event.StartDate,
            EndDate = @event.EndDate,
            OrganizerId = @event.OrganizerId,
            OrganizerName = organizer?.Name ?? organizer?.UserName,
            Link = @event.Link,
            Location = @event.Location,
            IsActive = @event.IsActive,
            CurrentRegistrationCount = (int)registrationCount,
            IsRegistered = currentUserRegistration != null,
            CurrentUserRegistrationId = currentUserRegistration?.Id,
            CreationTime = @event.CreationTime,
            CreatorId = @event.CreatorId,
            LastModificationTime = @event.LastModificationTime,
            LastModifierId = @event.LastModifierId
        };
    }
}
