using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YapayZekaCVAnalizi.Domain.Entities;

namespace YapayZekaCVAnalizi.Infrastructure.Configurations;

internal sealed class CvInfoConfiguration : IEntityTypeConfiguration<CvInfo>
{
    public void Configure(EntityTypeBuilder<CvInfo> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.FullName)
            .HasColumnType("varchar(255)")
            .IsRequired();

        builder.Property(x => x.Email)
            .HasColumnType("varchar(255)")
            .IsRequired();

        builder.Property(x => x.PhoneNumber)
            .HasColumnType("varchar(20)");

        builder.Property(x => x.Summary)
            .HasColumnType("varchar(2000)");

        builder.Property(x => x.UpdatedAt)
            .IsRequired();

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.CvAnalysisId)
            .IsRequired(false);

        builder.Property(x => x.AnalysisType)
            .HasConversion<int>()
            .IsRequired();

        builder.ToTable("CvInfos");
    }
}
