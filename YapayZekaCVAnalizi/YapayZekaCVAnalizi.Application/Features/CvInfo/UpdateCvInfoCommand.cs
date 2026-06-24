using MediatR;
using YapayZekaCVAnalizi.Application.DTOs;

namespace YapayZekaCVAnalizi.Application.Features.CvInfo.Commands;

public sealed record UpdateCvInfoCommand(
    Guid Id,
    string FullName,
    string Email,
    string PhoneNumber,
    string Summary) : IRequest<CvInfoDto>;
