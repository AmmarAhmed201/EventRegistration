using Volo.Abp.Modularity;

namespace EventRegistration;

public abstract class EventRegistrationApplicationTestBase<TStartupModule> : EventRegistrationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
