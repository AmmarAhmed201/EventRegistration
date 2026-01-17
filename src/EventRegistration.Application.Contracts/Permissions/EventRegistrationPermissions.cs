namespace EventRegistration.Permissions;

public static class EventRegistrationPermissions
{
    public const string GroupName = "EventRegistration";

    public static class Dashboard
    {
        public const string DashboardGroup = GroupName + ".Dashboard";
        public const string Host = DashboardGroup + ".Host";
        public const string Tenant = DashboardGroup + ".Tenant";
    }

    public static class Books
    {
        public const string Default = GroupName + ".Books";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Events
    {
        public const string Default = GroupName + ".Events";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
        public const string ViewRegistrations = Default + ".ViewRegistrations";
    }

    public static class EventRegistrations
    {
        public const string Default = GroupName + ".EventRegistrations";
        public const string Register = Default + ".Register";
        public const string Cancel = Default + ".Cancel";
    }
}
