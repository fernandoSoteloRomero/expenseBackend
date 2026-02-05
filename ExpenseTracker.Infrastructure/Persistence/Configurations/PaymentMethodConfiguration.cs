using ExpenseTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTracker.Infrastructure.Persistence.Configurations;

public class PaymentMethodConfiguration : IEntityTypeConfiguration<PaymentMethod>
{
  public void Configure(EntityTypeBuilder<PaymentMethod> builder)
  {
    builder.ToTable("PaymentMethods");

    builder.HasKey(pm => pm.Id);

    builder.Property(pm => pm.Name)
      .IsRequired()
      .HasMaxLength(100);
  }
}