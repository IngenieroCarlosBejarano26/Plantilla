using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApp.Domain.Customers;
using MyApp.Domain.Customers.ValueObjects;

namespace MyApp.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.CreatedAtUtc).IsRequired();
        builder.Property(x => x.CreatedBy).HasMaxLength(256);
        builder.Property(x => x.UpdatedBy).HasMaxLength(256);

        builder.Property(x => x.Email)
            .HasConversion(v => v.Value, v => Email.Create(v))
            .HasColumnName("Email")
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.PhoneNumber)
            .HasConversion(
                v => v != null ? v.Value : null,
                v => v != null ? PhoneNumber.Create(v) : null)
            .HasColumnName("PhoneNumber")
            .HasMaxLength(30);

        builder.Ignore(x => x.FullName);
        builder.Ignore(x => x.DomainEvents);
    }
}
