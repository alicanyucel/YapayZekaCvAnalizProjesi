using MediatR;
using YapayZekaCVAnalizi.Application.Models;

namespace YapayZekaCVAnalizi.Application.Features.CvAnalysis
{
    public sealed record AnalyzeMockCvCommand(
        int Count = 10) : IRequest<CvAnalysisResponse>;
}
