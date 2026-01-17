using System;
using Volo.Abp.Application.Dtos;

namespace EventRegistration.Events;

public class EventRegistrationDto : CreationAuditedEntityDto<Guid>
{
    public Guid EventId { get; set; }
    public string? EventNameEn { get; set; }
    public string? EventNameAr { get; set; }
    public Guid UserId { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
}
