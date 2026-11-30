using CityReport.Application.Auth.Dtos;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Identity;
using CityReport.Application.Users.Dtos;
using CityReport.Domain.Entities;
using CityReport.Domain.Enums;
using CityReport.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CityReport.Infrastructure.Identity;

public sealed class UserService(AppDbContext db, UserAccessReader accessReader, TimeProvider timeProvider) : IUserService
{
    public async Task<UserDto?> GetByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(candidate => candidate.Id == userId, cancellationToken);
        if (user is null)
        {
            return null;
        }

        var address = await db.UserAddresses.AsNoTracking().FirstOrDefaultAsync(candidate => candidate.UserId == userId, cancellationToken);
        var access = await accessReader.ReadAsync([userId], cancellationToken);
        return UserDtoFactory.Create(user, access[userId], address);
    }

    public async Task<IReadOnlyList<UserDto>> ListAsync(CancellationToken cancellationToken)
    {
        var users = await db.Users.AsNoTracking().OrderByDescending(user => user.CreatedAtUtc).ToListAsync(cancellationToken);
        var ids = users.Select(user => user.Id).ToList();
        var addresses = await db.UserAddresses.AsNoTracking()
            .Where(address => ids.Contains(address.UserId))
            .ToDictionaryAsync(address => address.UserId, cancellationToken);
        var access = await accessReader.ReadAsync(ids, cancellationToken);

        return users
            .Select(user => UserDtoFactory.Create(user, access[user.Id], addresses.GetValueOrDefault(user.Id)))
            .ToList();
    }

    public async Task<UserDto> UpdateProfileAsync(Guid userId, UpdateProfileDto profile, CancellationToken cancellationToken)
    {
        var user = await db.Users.FirstOrDefaultAsync(candidate => candidate.Id == userId, cancellationToken)
            ?? throw new NotFoundException("user_not_found");

        user.DisplayName = profile.DisplayName;
        user.DateOfBirth = profile.DateOfBirth;
        user.PhoneNumber = profile.PhoneNumber;
        user.ProfilePictureUrl = profile.ProfilePictureUrl;
        user.UpdatedAtUtc = timeProvider.GetUtcNow().UtcDateTime;

        var existing = await db.UserAddresses.FirstOrDefaultAsync(candidate => candidate.UserId == userId, cancellationToken);
        if (profile.Address is null)
        {
            if (existing is not null)
            {
                db.UserAddresses.Remove(existing);
            }
        }
        else
        {
            var address = existing ?? new UserAddress { UserId = userId };
            Apply(address, profile.Address);
            if (existing is null)
            {
                db.UserAddresses.Add(address);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(userId, cancellationToken))!;
    }

    public async Task<UserDto> SetStatusAsync(Guid userId, UserStatus status, CancellationToken cancellationToken)
    {
        var user = await db.Users.FirstOrDefaultAsync(candidate => candidate.Id == userId, cancellationToken)
            ?? throw new NotFoundException("user_not_found");

        user.Status = status;
        user.UpdatedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(userId, cancellationToken))!;
    }

    public async Task<UserStatsDto> GetStatsAsync(DateTime nowUtc, int months, CancellationToken cancellationToken)
    {
        var total = await db.Users.CountAsync(cancellationToken);
        var active = await db.Users.CountAsync(user => user.Status == UserStatus.Active, cancellationToken);
        var unconfirmed = await db.Users.CountAsync(user => !user.EmailConfirmed, cancellationToken);

        var firstMonth = new DateTime(nowUtc.Year, nowUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(-(months - 1));
        var createdDates = await db.Users
            .Where(user => user.CreatedAtUtc >= firstMonth)
            .Select(user => user.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var registrations = Enumerable.Range(0, months)
            .Select(offset => firstMonth.AddMonths(offset))
            .Select(month => new MonthlyCountDto(
                month.ToString("yyyy-MM"),
                createdDates.Count(date => date.Year == month.Year && date.Month == month.Month)))
            .ToList();

        return new UserStatsDto(total, active, total - active, unconfirmed, registrations);
    }

    private static void Apply(UserAddress target, AddressDto source)
    {
        target.PostalCode = source.PostalCode.Trim();
        target.Street = source.Street.Trim();
        target.Number = source.Number.Trim();
        target.Complement = string.IsNullOrWhiteSpace(source.Complement) ? null : source.Complement.Trim();
        target.Neighborhood = source.Neighborhood.Trim();
        target.City = source.City.Trim();
        target.State = source.State.Trim();
        target.Country = source.Country.Trim().ToUpperInvariant();
        target.IbgeStateCode = string.IsNullOrWhiteSpace(source.IbgeStateCode) ? null : source.IbgeStateCode.Trim();
        target.IbgeMunicipalityCode = string.IsNullOrWhiteSpace(source.IbgeMunicipalityCode) ? null : source.IbgeMunicipalityCode.Trim();
        target.Latitude = source.Latitude;
        target.Longitude = source.Longitude;
    }
}
