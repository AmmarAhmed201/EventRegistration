namespace EventRegistration;

public static class EventRegistrationDomainErrorCodes
{
    public const string NotEventOwner = "EventRegistration:NotEventOwner";
    public const string EventNotActive = "EventRegistration:EventNotActive";
    public const string AlreadyRegistered = "EventRegistration:AlreadyRegistered";
    public const string EventAtCapacity = "EventRegistration:EventAtCapacity";
    public const string NotRegistrationOwner = "EventRegistration:NotRegistrationOwner";
    public const string CancellationDeadlinePassed = "EventRegistration:CancellationDeadlinePassed";
}
