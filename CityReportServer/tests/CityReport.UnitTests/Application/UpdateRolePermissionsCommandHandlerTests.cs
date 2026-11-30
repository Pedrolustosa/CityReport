using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Identity;
using CityReport.Application.Roles.UpdateRolePermissions;
using CityReport.Domain.Constants;
using NSubstitute;

namespace CityReport.UnitTests.Application;

public class UpdateRolePermissionsCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_AdminRole_ThrowsRoleLocked()
    {
        var handler = new UpdateRolePermissionsCommandHandler(Substitute.For<IRoleService>());

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => handler.HandleAsync(new UpdateRolePermissionsCommand(AppRoles.Admin, [AppPermissions.Profile.View]), CancellationToken.None));

        Assert.Equal("role_locked", exception.Code);
    }

    [Fact]
    public void Validate_UnknownPermission_IsInvalid()
    {
        var validator = new UpdateRolePermissionsCommandValidator();

        var result = validator.Validate(new UpdateRolePermissionsCommand(AppRoles.User, ["Does.Not.Exist"]));

        Assert.False(result.IsValid);
    }
}
