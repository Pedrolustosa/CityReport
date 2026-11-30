using CityReport.Domain.Enums;

namespace CityReport.API.Contracts.Requests.Users;

public sealed record UpdateUserStatusRequest(UserStatus Status);
