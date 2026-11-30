namespace CityReport.Application.Roles.Dtos;

public sealed record RoleDto(string Name, IReadOnlyList<string> Permissions, bool IsLocked);
