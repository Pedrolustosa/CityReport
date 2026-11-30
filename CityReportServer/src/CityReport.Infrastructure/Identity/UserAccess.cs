namespace CityReport.Infrastructure.Identity;

public sealed record UserAccess(IReadOnlyList<string> Roles, IReadOnlyList<string> Permissions);
