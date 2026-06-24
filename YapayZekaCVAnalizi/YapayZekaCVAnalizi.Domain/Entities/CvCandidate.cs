using YapayZekaCVAnalizi.Domain.Abstractions;

namespace YapayZekaCVAnalizi.Domain.Entities;

public sealed class CvCandidate : Entity
{
    public int Rank { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string PdfFileName { get; set; } = string.Empty;
    public double AverageScore { get; set; }
    public string ShortEvaluation { get; set; } = string.Empty;

    public Guid CvAnalysisId { get; set; }
    public CvAnalysis CvAnalysis { get; set; } = null!;

    public DetailedScore DetailedScores { get; set; } = null!;
}
