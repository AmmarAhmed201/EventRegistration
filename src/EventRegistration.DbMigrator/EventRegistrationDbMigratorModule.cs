using EventRegistration.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace EventRegistration.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(EventRegistrationEntityFrameworkCoreModule),
    typeof(EventRegistrationApplicationContractsModule)
)]
public class EventRegistrationDbMigratorModule : AbpModule
{
}
