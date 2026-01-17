using EventRegistration.Books;
using Xunit;

namespace EventRegistration.EntityFrameworkCore.Applications.Books;

[Collection(EventRegistrationTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<EventRegistrationEntityFrameworkCoreTestModule>
{

}