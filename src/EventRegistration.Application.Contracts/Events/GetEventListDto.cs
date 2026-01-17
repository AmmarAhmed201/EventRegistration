using Volo.Abp.Application.Dtos;

namespace EventRegistration.Events;

public class GetEventListDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsOnline { get; set; }
    public bool MyEventsOnly { get; set; }
}
