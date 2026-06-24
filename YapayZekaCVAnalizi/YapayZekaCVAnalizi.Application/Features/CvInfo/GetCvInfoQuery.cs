using MediatR;
using YapayZekaCVAnalizi.Application.DTOs;

namespace YapayZekaCVAnalizi.Application.Features.CvInfo.Queries;

public sealed record GetCvInfoQuery(Guid Id) : IRequest<CvInfoDto?>;
