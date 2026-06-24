using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YapayZekaCVAnalizi.Domain.Entities;

namespace YapayZekaCVAnalizi.Infrastructure.Configurations;

internal sealed class CvAnalysisConfiguration : IEntityTypeConfiguration<CvAnalysis>
{
    public void Configure(EntityTypeBuilder<CvAnalysis> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status)
            .HasColumnType("varchar(50)")
            .IsRequired();

        builder.Property(x => x.ProcessedCVCount)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.HasMany(x => x.TopCandidates)
            .WithOne(x => x.CvAnalysis)
            .HasForeignKey(x => x.CvAnalysisId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("CvAnalyses");
    }
}
