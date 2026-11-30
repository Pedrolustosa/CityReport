namespace CityReport.Application.Users.Dtos;

public sealed record UserStatsDto(int Total, int Active, int Inactive, int Unconfirmed, IReadOnlyList<MonthlyCountDto> Registrations);
