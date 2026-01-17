using System;
using Volo.Abp.Application.Dtos;

namespace EventRegistration.Events;

public class EventDto : FullAuditedEntityDto<Guid>
{
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public int? Capacity { get; set; }
    public bool IsOnline { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Guid OrganizerId { get; set; }
    public string? OrganizerName { get; set; }
    public string? Link { get; set; }
    public string? Location { get; set; }
    public bool IsActive { get; set; }
    public int CurrentRegistrationCount { get; set; }
    public bool IsRegistered { get; set; }
    public Guid? CurrentUserRegistrationId { get; set; }
}
