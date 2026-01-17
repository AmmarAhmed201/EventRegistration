using EventRegistration.Localization;
using Volo.Abp.Application.Services;

namespace EventRegistration;

/* Inherit your application services from this class.
 */
public abstract class EventRegistrationAppService : ApplicationService
{
    protected EventRegistrationAppService()
    {
        LocalizationResource = typeof(EventRegistrationResource);
    }
}
