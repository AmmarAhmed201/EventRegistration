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
using System.Linq.Dynamic.Core;

namespace EventRegistration.Events;

[Authorize]
public class EventRegistrationAppService : ApplicationService, IEventRegistrationAppService
{
    private readonly IRepository<EventRegistration, Guid> _registrationRepository;
    private readonly IEventRepository _eventRepository;
    private readonly EventManager _eventManager;
    private readonly IRepository<IdentityUser, Guid> _userRepository;

    public EventRegistrationAppService(
        IRepository<EventRegistration, Guid> registrationRepository,
        IEventRepository eventRepository,
        EventManager eventManager,
        IRepository<IdentityUser, Guid> userRepository)
    {
        _registrationRepository = registrationRepository;
        _eventRepository = eventRepository;
        _eventManager = eventManager;
        _userRepository = userRepository;
    }

    [Authorize(EventRegistrationPermissions.EventRegistrations.Register)]
    public async Task<EventRegistrationDto> RegisterAsync(Guid eventId)
    {
        var registration = await _eventManager.RegisterAsync(eventId, CurrentUser.GetId());
        return await MapToRegistrationDtoAsync(registration);
    }

    [Authorize(EventRegistrationPermissions.EventRegistrations.Cancel)]
    public async Task CancelAsync(Guid registrationId)
    {
        await _eventManager.CancelRegistrationAsync(registrationId, CurrentUser.GetId());
    }

    [Authorize(EventRegistrationPermissions.Events.ViewRegistrations)]
    public async Task<PagedResultDto<EventRegistrationDto>> GetListAsync(GetEventRegistrationListDto input)
    {
        if (!input.EventId.HasValue)
        {
            return new PagedResultDto<EventRegistrationDto>(0, []);
        }

        var @event = await _eventRepository.GetAsync(input.EventId.Value);
        _eventManager.ValidateOwnership(@event, CurrentUser.GetId());

        var queryable = await _registrationRepository.GetQueryableAsync();
        var query = queryable.Where(r => r.EventId == input.EventId.Value);

        var totalCount = await AsyncExecuter.CountAsync(query);

        query = query
            .OrderByDescending(r => r.CreationTime)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var registrations = await AsyncExecuter.ToListAsync(query);

        var dtos = new List<EventRegistrationDto>();
        foreach (var registration in registrations)
        {
            dtos.Add(await MapToRegistrationDtoAsync(registration));
        }

        return new PagedResultDto<EventRegistrationDto>(totalCount, dtos);
    }

    public async Task<PagedResultDto<EventRegistrationDto>> GetMyRegistrationsAsync(PagedAndSortedResultRequestDto input)
    {
        var currentUserId = CurrentUser.GetId();

        var queryable = await _registrationRepository.GetQueryableAsync();
        var query = queryable.Where(r => r.UserId == currentUserId);

        var totalCount = await AsyncExecuter.CountAsync(query);

        query = query
            .OrderByDescending(r => r.CreationTime)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var registrations = await AsyncExecuter.ToListAsync(query);

        var dtos = new List<EventRegistrationDto>();
        foreach (var registration in registrations)
        {
            dtos.Add(await MapToRegistrationDtoAsync(registration));
        }

        return new PagedResultDto<EventRegistrationDto>(totalCount, dtos);
    }

    private async Task<EventRegistrationDto> MapToRegistrationDtoAsync(EventRegistration registration)
    {
        var @event = await _eventRepository.FindAsync(registration.EventId);
        var user = await _userRepository.FindAsync(registration.UserId);

        return new EventRegistrationDto
        {
            Id = registration.Id,
            EventId = registration.EventId,
            EventNameEn = @event?.NameEn,
            EventNameAr = @event?.NameAr,
            UserId = registration.UserId,
            UserName = user?.Name ?? user?.UserName,
            UserEmail = user?.Email,
            CreationTime = registration.CreationTime,
            CreatorId = registration.CreatorId
        };
    }
}
