using Xunit;

namespace EventRegistration.EntityFrameworkCore;

[CollectionDefinition(EventRegistrationTestConsts.CollectionDefinitionName)]
public class EventRegistrationEntityFrameworkCoreCollection : ICollectionFixture<EventRegistrationEntityFrameworkCoreFixture>
{

}
