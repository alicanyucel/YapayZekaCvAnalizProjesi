using YapayZekaCVAnalizi.Application.Models;

namespace YapayZekaCVAnalizi.Application.Services
{
    public interface ICvAnalysisService
    {
        Task<CvAnalysisResponse> AnalyzeAsync(IEnumerable<CvAnalysisInputFile> files, CancellationToken cancellationToken = default);
        Task<CvAnalysisResponse> AnalyzeMockAsync(int count = 10, CancellationToken cancellationToken = default);
    }
}
