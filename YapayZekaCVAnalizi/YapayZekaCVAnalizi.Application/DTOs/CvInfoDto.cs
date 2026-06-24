using YapayZekaCVAnalizi.Domain.Entities;

namespace YapayZekaCVAnalizi.Application.DTOs;

public sealed class CvInfoDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }

    // Veri kaynağı bilgisi
    public Guid? CvAnalysisId { get; set; }
    public AnalysisType AnalysisType { get; set; } = AnalysisType.Real;
}
