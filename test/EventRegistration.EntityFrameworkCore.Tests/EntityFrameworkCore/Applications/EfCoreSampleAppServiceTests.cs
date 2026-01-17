using EventRegistration.Samples;
using Xunit;

namespace EventRegistration.EntityFrameworkCore.Applications;

[Collection(EventRegistrationTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<EventRegistrationEntityFrameworkCoreTestModule>
{

}
