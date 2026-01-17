using Volo.Abp.Modularity;

namespace EventRegistration;

[DependsOn(
    typeof(EventRegistrationApplicationModule),
    typeof(EventRegistrationDomainTestModule)
)]
public class EventRegistrationApplicationTestModule : AbpModule
{

}
