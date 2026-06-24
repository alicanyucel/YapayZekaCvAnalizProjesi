using YapayZekaCVAnalizi.Domain.Abstractions;

namespace YapayZekaCVAnalizi.Domain.Entities;

public sealed class CvAnalysis : Entity
{
    public string Status { get; set; } = "success";
    public int ProcessedCVCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<CvCandidate> TopCandidates { get; set; } = [];
}
