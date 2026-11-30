namespace CityReport.API.Contracts.Responses.Roles;

public sealed record RolesResponse(IReadOnlyList<RoleResponse> Roles, IReadOnlyList<string> AvailablePermissions);
