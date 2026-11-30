namespace CityReport.Domain.Constants;

public static class AppPermissions
{
    public const string ClaimType = "permission";

    public static class Profile
    {
        public const string View = "Profile.View";
        public const string Update = "Profile.Update";
    }

    public static class Users
    {
        public const string View = "Users.View";
        public const string Create = "Users.Create";
        public const string Update = "Users.Update";
        public const string Delete = "Users.Delete";
    }

    public static class Roles
    {
        public const string View = "Roles.View";
        public const string Create = "Roles.Create";
        public const string Update = "Roles.Update";
        public const string Delete = "Roles.Delete";
    }

    public static class Location
    {
        public const string View = "Location.View";
        public const string Search = "Location.Search";
        public const string Route = "Location.Route";
    }

    public static IReadOnlyList<string> All { get; } =
    [
        Profile.View,
        Profile.Update,
        Users.View,
        Users.Create,
        Users.Update,
        Users.Delete,
        Roles.View,
        Roles.Create,
        Roles.Update,
        Roles.Delete,
        Location.View,
        Location.Search,
        Location.Route
    ];

    public static IReadOnlyList<string> UserDefaults { get; } =
    [
        Profile.View,
        Profile.Update,
        Location.View,
        Location.Search,
        Location.Route
    ];
}
