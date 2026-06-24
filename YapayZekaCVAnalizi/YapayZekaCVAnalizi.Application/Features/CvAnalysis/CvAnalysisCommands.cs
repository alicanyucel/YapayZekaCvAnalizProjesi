using MediatR;
using YapayZekaCVAnalizi.Application.Models;

namespace YapayZekaCVAnalizi.Application.Features.CvAnalysis
{
    public sealed record AnalyzeCvCommand(
        IEnumerable<CvAnalysisInputFile> Files) : IRequest<CvAnalysisResponse>;
}
