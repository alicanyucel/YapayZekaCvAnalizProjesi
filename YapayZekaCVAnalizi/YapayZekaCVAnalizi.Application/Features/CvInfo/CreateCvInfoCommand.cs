using MediatR;
using YapayZekaCVAnalizi.Application.DTOs;
using YapayZekaCVAnalizi.Domain.Entities;

namespace YapayZekaCVAnalizi.Application.Features.CvInfo.Commands;

public sealed record CreateCvInfoCommand(
    string FullName,
    string Email,
    string PhoneNumber,
    string Summary,
    Guid UserId,
    Guid? CvAnalysisId = null,
    AnalysisType AnalysisType = AnalysisType.Real) : IRequest<CvInfoDto>;
