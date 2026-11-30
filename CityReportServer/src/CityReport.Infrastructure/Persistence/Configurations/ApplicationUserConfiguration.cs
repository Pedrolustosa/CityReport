using CityReport.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CityReport.Infrastructure.Persistence.Configurations;

public sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        var utc = new ValueConverter<DateTime, DateTime>(
            value => value.ToUniversalTime(),
            value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

        var nullableUtc = new ValueConverter<DateTime?, DateTime?>(
            value => value.HasValue ? value.Value.ToUniversalTime() : value,
            value => value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : value);

        builder.Property(user => user.DisplayName).HasMaxLength(100).IsRequired();
        builder.Property(user => user.ProfilePictureUrl).HasMaxLength(2048);
        builder.Property(user => user.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(user => user.CreatedAtUtc).HasConversion(utc);
        builder.Property(user => user.UpdatedAtUtc).HasConversion(utc);
        builder.Property(user => user.TermsAcceptedAt).HasConversion(nullableUtc);
        builder.Property(user => user.PrivacyPolicyAcceptedAt).HasConversion(nullableUtc);
    }
}
