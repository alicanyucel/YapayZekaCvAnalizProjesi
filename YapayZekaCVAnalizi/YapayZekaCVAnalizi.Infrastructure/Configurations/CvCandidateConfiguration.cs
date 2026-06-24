using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YapayZekaCVAnalizi.Domain.Entities;

namespace YapayZekaCVAnalizi.Infrastructure.Configurations;

internal sealed class CvCandidateConfiguration : IEntityTypeConfiguration<CvCandidate>
{
    public void Configure(EntityTypeBuilder<CvCandidate> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Rank)
            .IsRequired();

        builder.Property(x => x.CandidateName)
            .HasColumnType("varchar(255)")
            .IsRequired();

        builder.Property(x => x.PdfFileName)
            .HasColumnType("varchar(500)")
            .IsRequired();

        builder.Property(x => x.AverageScore)
            .IsRequired();

        builder.Property(x => x.ShortEvaluation)
            .HasColumnType("varchar(1000)");

        builder.HasOne(x => x.DetailedScores)
            .WithOne(x => x.CvCandidate)
            .HasForeignKey<DetailedScore>(x => x.CvCandidateId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("CvCandidates");
    }
}
