namespace YapayZekaCVAnalizi.Application.DTOs;

public sealed class CvCandidateDto
{
    public Guid Id { get; set; }
    public int Rank { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string PdfFileName { get; set; } = string.Empty;
    public DetailedScoresDto DetailedScores { get; set; } = new();
    public double AverageScore { get; set; }
    public string ShortEvaluation { get; set; } = string.Empty;
}
