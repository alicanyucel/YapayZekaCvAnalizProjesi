namespace YapayZekaCVAnalizi.Application.DTOs;

public sealed class CvAnalysisDto
{
    public Guid Id { get; set; }
    public string Status { get; set; } = "success";
    public int ProcessedCVCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<CvCandidateDto> TopCandidates { get; set; } = [];
}
