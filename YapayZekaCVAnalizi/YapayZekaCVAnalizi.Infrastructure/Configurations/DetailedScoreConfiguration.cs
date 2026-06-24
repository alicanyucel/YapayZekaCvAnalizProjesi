using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YapayZekaCVAnalizi.Domain.Entities;

namespace YapayZekaCVAnalizi.Infrastructure.Configurations;

internal sealed class DetailedScoreConfiguration : IEntityTypeConfiguration<DetailedScore>
{
    public void Configure(EntityTypeBuilder<DetailedScore> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.UniversityAndDepartment)
            .IsRequired();

        builder.Property(x => x.ForeignLanguages)
            .IsRequired();

        builder.Property(x => x.Projects)
            .IsRequired();

        builder.Property(x => x.Internships)
            .IsRequired();

        builder.Property(x => x.AiCompetency)
            .IsRequired();

        builder.ToTable("DetailedScores");
    }
}
