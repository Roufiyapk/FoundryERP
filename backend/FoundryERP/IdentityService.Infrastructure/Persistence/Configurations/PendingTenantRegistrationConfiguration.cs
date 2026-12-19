using IdentityService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IdentityService.Infrastructure.Persistence.Configurations;

public class PendingTenantRegistrationConfiguration
    : IEntityTypeConfiguration<PendingTenantRegistration>
{
    public void Configure(
        EntityTypeBuilder<PendingTenantRegistration> builder)
    {
        builder.ToTable("PendingTenantRegistrations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CompanyName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.IndustryType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.CompanyEmail)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(20);

        builder.Property(x => x.Country)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.AdminEmail)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.PasswordHash)
            .IsRequired();

        builder.Property(x => x.OtpHash)
            .IsRequired();

        builder.Property(x => x.OtpExpiresAt)
            .IsRequired();

        builder.Property(x => x.FailedAttempts)
            .HasDefaultValue(0);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.ExpiresAt)
            .IsRequired();

        builder.HasIndex(x => x.AdminEmail);
    }
}