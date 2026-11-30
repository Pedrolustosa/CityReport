using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Identity;
using CityReport.Application.Users.SetUserStatus;
using CityReport.Domain.Enums;
using NSubstitute;

namespace CityReport.UnitTests.Application;

public class SetUserStatusCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_DeactivatingSelf_ThrowsCannotDeactivateSelf()
    {
        var userId = Guid.NewGuid();
        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.GetUserId().Returns(userId);
        var handler = new SetUserStatusCommandHandler(currentUser, Substitute.For<IUserService>());

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => handler.HandleAsync(new SetUserStatusCommand(userId, UserStatus.Inactive), CancellationToken.None));

        Assert.Equal("cannot_deactivate_self", exception.Code);
        Assert.Equal(422, exception.StatusCode);
    }

    [Fact]
    public async Task HandleAsync_DeactivatingAnotherUser_DelegatesToService()
    {
        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.GetUserId().Returns(Guid.NewGuid());
        var users = Substitute.For<IUserService>();
        var target = Guid.NewGuid();
        var handler = new SetUserStatusCommandHandler(currentUser, users);

        await handler.HandleAsync(new SetUserStatusCommand(target, UserStatus.Inactive), CancellationToken.None);

        await users.Received(1).SetStatusAsync(target, UserStatus.Inactive, Arg.Any<CancellationToken>());
    }
}
