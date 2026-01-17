using EventRegistration.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace EventRegistration.Permissions;

public class EventRegistrationPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(EventRegistrationPermissions.GroupName);

        myGroup.AddPermission(EventRegistrationPermissions.Dashboard.Host, L("Permission:Dashboard"), MultiTenancySides.Host);
        myGroup.AddPermission(EventRegistrationPermissions.Dashboard.Tenant, L("Permission:Dashboard"), MultiTenancySides.Tenant);

        var booksPermission = myGroup.AddPermission(EventRegistrationPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(EventRegistrationPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(EventRegistrationPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(EventRegistrationPermissions.Books.Delete, L("Permission:Books.Delete"));

        var eventsPermission = myGroup.AddPermission(EventRegistrationPermissions.Events.Default, L("Permission:Events"));
        eventsPermission.AddChild(EventRegistrationPermissions.Events.Create, L("Permission:Events.Create"));
        eventsPermission.AddChild(EventRegistrationPermissions.Events.Edit, L("Permission:Events.Edit"));
        eventsPermission.AddChild(EventRegistrationPermissions.Events.Delete, L("Permission:Events.Delete"));
        eventsPermission.AddChild(EventRegistrationPermissions.Events.ViewRegistrations, L("Permission:Events.ViewRegistrations"));

        var eventRegistrationsPermission = myGroup.AddPermission(EventRegistrationPermissions.EventRegistrations.Default, L("Permission:EventRegistrations"));
        eventRegistrationsPermission.AddChild(EventRegistrationPermissions.EventRegistrations.Register, L("Permission:EventRegistrations.Register"));
        eventRegistrationsPermission.AddChild(EventRegistrationPermissions.EventRegistrations.Cancel, L("Permission:EventRegistrations.Cancel"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<EventRegistrationResource>(name);
    }
}
