namespace CityReport.API.Contracts.Responses.Dashboard;

public sealed record UserStatsResponse(int Total, int Active, int Inactive, int Unconfirmed, IReadOnlyList<MonthlyCountResponse> Registrations);
