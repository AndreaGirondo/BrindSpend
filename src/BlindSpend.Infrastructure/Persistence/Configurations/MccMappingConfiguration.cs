using BlindSpend.Domain.Categories;
using BlindSpend.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlindSpend.Infrastructure.Persistence.Configurations;

public class MccMappingConfiguration : IEntityTypeConfiguration<MccMapping>
{
    public void Configure(EntityTypeBuilder<MccMapping> builder)
    {
        builder.HasKey(m => m.Mcc); // the MCC itself is the key: one category per code
        builder.Property(m => m.Mcc).HasMaxLength(4).IsFixedLength();

        builder.HasOne<Category>().WithMany().HasForeignKey(m => m.CategoryId).OnDelete(DeleteBehavior.Cascade);

        builder.HasData(ReferenceData.MccMappings);
    }
}
