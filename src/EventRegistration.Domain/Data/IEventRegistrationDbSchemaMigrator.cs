using System.Threading.Tasks;

namespace EventRegistration.Data;

public interface IEventRegistrationDbSchemaMigrator
{
    Task MigrateAsync();
}
