using System;
using Volo.Abp.Application.Dtos;

namespace EventRegistration.Events;

public class GetEventRegistrationListDto : PagedAndSortedResultRequestDto
{
    public Guid? EventId { get; set; }
}
