using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace EventRegistration.Events;

public class Event : FullAuditedAggregateRoot<Guid>
{
    public string NameEn { get; private set; } = null!;
    public string NameAr { get; private set; } = null!;
    public int? Capacity { get; private set; }
    public bool IsOnline { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public Guid OrganizerId { get; private set; }
    public string? Link { get; private set; }
    public string? Location { get; private set; }
    public bool IsActive { get; private set; }

    private Event() { }

    internal Event(
        Guid id,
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
        : base(id)
    {
        SetName(nameEn, nameAr);
        SetDates(startDate, endDate);
        SetOnlineDetails(isOnline, link, location, capacity);
        OrganizerId = organizerId;
        IsActive = isActive;
    }

    internal void Update(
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
        SetName(nameEn, nameAr);
        SetDates(startDate, endDate);
        SetOnlineDetails(isOnline, link, location, capacity);
        IsActive = isActive;
    }

    private void SetName(string nameEn, string nameAr)
    {
        NameEn = Check.NotNullOrWhiteSpace(nameEn, nameof(nameEn), EventConsts.MaxNameLength);
        NameAr = Check.NotNullOrWhiteSpace(nameAr, nameof(nameAr), EventConsts.MaxNameLength);
    }

    private void SetDates(DateTime startDate, DateTime endDate)
    {
        if (endDate <= startDate)
        {
            throw new ArgumentException("End date must be after start date.");
        }
        StartDate = startDate;
        EndDate = endDate;
    }

    private void SetOnlineDetails(bool isOnline, string? link, string? location, int? capacity)
    {
        IsOnline = isOnline;
        if (isOnline)
        {
            Link = Check.NotNullOrWhiteSpace(link, nameof(link), EventConsts.MaxLinkLength);
            Location = null;
            Capacity = null;
        }
        else
        {
            Location = Check.NotNullOrWhiteSpace(location, nameof(location), EventConsts.MaxLocationLength);
            Capacity = capacity ?? throw new ArgumentException("Capacity is required for non-online events.");
            Link = null;
        }
    }

    internal void Activate() => IsActive = true;
    internal void Deactivate() => IsActive = false;
}
