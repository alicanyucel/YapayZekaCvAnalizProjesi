using YapayZekaCVAnalizi.Domain.Abstractions;

namespace YapayZekaCVAnalizi.Domain.Entities;

public sealed class DetailedScore : Entity
{
    public int UniversityAndDepartment { get; set; }
    public int ForeignLanguages { get; set; }
    public int Projects { get; set; }
    public int Internships { get; set; }
    public int AiCompetency { get; set; }

    public Guid CvCandidateId { get; set; }
    public CvCandidate CvCandidate { get; set; } = null!;
}
