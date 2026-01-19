using Microsoft.EntityFrameworkCore;
using CltTest.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CltTest.Configuration;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Street).IsRequired().HasMaxLength(200);
        builder.Property(x => x.City).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Country).IsRequired().HasMaxLength(100);
        builder.Property(x => x.ZipCode).HasMaxLength(20);
    }
}