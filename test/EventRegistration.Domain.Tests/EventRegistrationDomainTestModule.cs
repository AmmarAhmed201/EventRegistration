using Volo.Abp.Modularity;

namespace EventRegistration;

[DependsOn(
    typeof(EventRegistrationDomainModule),
    typeof(EventRegistrationTestBaseModule)
)]
public class EventRegistrationDomainTestModule : AbpModule
{

}
