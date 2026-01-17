using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace EventRegistration.Events;

public interface IEventRegistrationAppService : IApplicationService
{
    Task<EventRegistrationDto> RegisterAsync(Guid eventId);
    Task CancelAsync(Guid registrationId);
    Task<PagedResultDto<EventRegistrationDto>> GetListAsync(GetEventRegistrationListDto input);
    Task<PagedResultDto<EventRegistrationDto>> GetMyRegistrationsAsync(PagedAndSortedResultRequestDto input);
}
