using CityReport.Application.Auth.Dtos;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Identity;

namespace CityReport.Application.Auth.Login;

public sealed class LoginCommandHandler(
    IAccountService accounts,
    IUserService users,
    ITokenService tokens) : ICommandHandler<LoginCommand, LoginResultDto>
{
    public async Task<LoginResultDto> HandleAsync(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var userId = await accounts.ValidateCredentialsAsync(email, request.Password, cancellationToken);
        var user = await users.GetByIdAsync(userId, cancellationToken)
            ?? throw new UnauthorizedException("invalid_credentials");

        var token = tokens.CreateToken(user);
        return new LoginResultDto(token.AccessToken, token.ExpiresAtUtc, user);
    }
}
