using System;
using System.ComponentModel.DataAnnotations;

namespace EventRegistration.Events;

public class CreateEventDto
{
    [Required]
    [StringLength(EventConsts.MaxNameLength)]
    public string NameEn { get; set; } = string.Empty;

    [Required]
    [StringLength(EventConsts.MaxNameLength)]
    public string NameAr { get; set; } = string.Empty;

    public int? Capacity { get; set; }

    public bool IsOnline { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [StringLength(EventConsts.MaxLinkLength)]
    public string? Link { get; set; }

    [StringLength(EventConsts.MaxLocationLength)]
    public string? Location { get; set; }

    public bool IsActive { get; set; } = true;
}
