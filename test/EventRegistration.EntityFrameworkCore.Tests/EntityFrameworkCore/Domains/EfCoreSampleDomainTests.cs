using EventRegistration.Samples;
using Xunit;

namespace EventRegistration.EntityFrameworkCore.Domains;

[Collection(EventRegistrationTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<EventRegistrationEntityFrameworkCoreTestModule>
{

}
