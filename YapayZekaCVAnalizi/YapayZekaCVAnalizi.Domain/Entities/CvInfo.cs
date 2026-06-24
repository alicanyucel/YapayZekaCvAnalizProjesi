using YapayZekaCVAnalizi.Domain.Abstractions;

namespace YapayZekaCVAnalizi.Domain.Entities;

public sealed class CvInfo : Entity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Guid UserId { get; set; }

    // Veri kaynağı bilgisi
    public Guid? CvAnalysisId { get; set; }
    public AnalysisType AnalysisType { get; set; } = AnalysisType.Real;
}

public enum AnalysisType
{
    Real = 0,      // AI'ın analiz ettiği gerçek CV'ler
    Mock = 1       // Test amaçlı mock veriler
}
