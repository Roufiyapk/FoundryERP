using IdentityService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IdentityService.Infrastructure.Persistence.Configurations;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.CompanyName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.TenantCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(t => t.TenantCode)
            .IsUnique();

        builder.Property(t => t.CompanyEmail)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.PhoneNumber)
            .HasMaxLength(20);

        builder.Property(t => t.Website)
            .HasMaxLength(250);

        builder.Property(t => t.IndustryType)
            .HasMaxLength(100);

        builder.Property(t => t.LogoUrl)
            .HasMaxLength(500);

        builder.Property(t => t.TaxRegistrationNumber)
            .HasMaxLength(100);

        builder.Property(t => t.AddressLine1)
            .HasMaxLength(250);

        builder.Property(t => t.AddressLine2)
            .HasMaxLength(250);

        builder.Property(t => t.City)
            .HasMaxLength(100);

        builder.Property(t => t.State)
            .HasMaxLength(100);

        builder.Property(t => t.PostalCode)
            .HasMaxLength(20);

        builder.Property(t => t.Country)
            .HasMaxLength(100);
    }
}
