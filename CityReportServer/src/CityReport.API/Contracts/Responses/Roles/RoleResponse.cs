namespace CityReport.API.Contracts.Responses.Roles;

public sealed record RoleResponse(string Name, IReadOnlyList<string> Permissions, bool IsLocked);
