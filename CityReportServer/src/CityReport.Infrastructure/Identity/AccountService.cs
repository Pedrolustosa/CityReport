using System.Buffers.Text;
using System.Text;
using CityReport.Application.Auth.Dtos;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Identity;
using CityReport.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace CityReport.Infrastructure.Identity;

public sealed class AccountService(UserManager<ApplicationUser> users, TimeProvider timeProvider) : IAccountService
{
    public async Task<PendingConfirmationDto> CreateUserAsync(CreateUserDto dto, string password, string role, CancellationToken cancellationToken)
    {
        if (await users.FindByEmailAsync(dto.Email) is not null)
        {
            throw new ConflictException("email_already_registered");
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = dto.Email,
            Email = dto.Email,
            DisplayName = dto.DisplayName,
            DateOfBirth = dto.DateOfBirth,
            PhoneNumber = dto.PhoneNumber,
            EmailConfirmed = false,
            Status = UserStatus.Active,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            TermsAcceptedAt = dto.TermsAcceptedAt,
            PrivacyPolicyAcceptedAt = dto.PrivacyPolicyAcceptedAt
        };

        var created = await users.CreateAsync(user, password);
        if (!created.Succeeded)
        {
            throw IdentityErrorMapper.ToValidationException(created.Errors);
        }

        var added = await users.AddToRoleAsync(user, role);
        if (!added.Succeeded)
        {
            await users.DeleteAsync(user);
            throw IdentityErrorMapper.ToValidationException(added.Errors);
        }

        return new PendingConfirmationDto(user.Id, dto.Email, user.DisplayName);
    }

    public async Task<string> GenerateConfirmationTokenAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await users.FindByIdAsync(userId.ToString()) ?? throw new NotFoundException("user_not_found");
        var token = await users.GenerateEmailConfirmationTokenAsync(user);
        return Base64Url.EncodeToString(Encoding.UTF8.GetBytes(token));
    }

    public async Task ConfirmEmailAsync(Guid userId, string token, CancellationToken cancellationToken)
    {
        string decoded;
        try
        {
            decoded = Encoding.UTF8.GetString(Base64Url.DecodeFromChars(token));
        }
        catch (FormatException)
        {
            throw new DomainException("invalid_confirmation_token");
        }

        var user = await users.FindByIdAsync(userId.ToString()) ?? throw new DomainException("invalid_confirmation_token");
        if (user.EmailConfirmed)
        {
            return;
        }

        var result = await users.ConfirmEmailAsync(user, decoded);
        if (!result.Succeeded)
        {
            throw new DomainException("invalid_confirmation_token");
        }
    }

    public async Task<Guid> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken)
    {
        var user = await users.FindByEmailAsync(email) ?? throw new UnauthorizedException("invalid_credentials");

        if (await users.IsLockedOutAsync(user))
        {
            throw new ForbiddenException("account_locked");
        }

        if (!await users.CheckPasswordAsync(user, password))
        {
            await users.AccessFailedAsync(user);
            if (await users.IsLockedOutAsync(user))
            {
                throw new ForbiddenException("account_locked");
            }

            throw new UnauthorizedException("invalid_credentials");
        }

        if (!user.EmailConfirmed)
        {
            throw new ForbiddenException("email_not_confirmed");
        }

        if (user.Status == UserStatus.Inactive)
        {
            throw new ForbiddenException("user_inactive");
        }

        await users.ResetAccessFailedCountAsync(user);
        return user.Id;
    }

    public async Task<PendingConfirmationDto?> FindPendingConfirmationAsync(string email, CancellationToken cancellationToken)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null || user.EmailConfirmed || user.Status != UserStatus.Active)
        {
            return null;
        }

        return new PendingConfirmationDto(user.Id, user.Email ?? email, user.DisplayName);
    }
}
