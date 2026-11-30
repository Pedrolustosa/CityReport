using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Roles.Dtos;

namespace CityReport.Application.Roles.ListRoles;

public sealed record ListRolesQuery : IQuery<RolesOverviewDto>;
