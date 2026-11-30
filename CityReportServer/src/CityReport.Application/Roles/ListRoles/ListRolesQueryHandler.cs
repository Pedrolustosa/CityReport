using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Identity;
using CityReport.Application.Roles.Dtos;

namespace CityReport.Application.Roles.ListRoles;

public sealed class ListRolesQueryHandler(IRoleService roles) : IQueryHandler<ListRolesQuery, RolesOverviewDto>
{
    public Task<RolesOverviewDto> HandleAsync(ListRolesQuery request, CancellationToken cancellationToken) =>
        roles.ListAsync(cancellationToken);
}
