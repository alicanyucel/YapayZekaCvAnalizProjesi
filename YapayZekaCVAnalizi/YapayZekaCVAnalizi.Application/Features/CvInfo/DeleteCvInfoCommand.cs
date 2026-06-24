using MediatR;

namespace YapayZekaCVAnalizi.Application.Features.CvInfo.Commands;

public sealed record DeleteCvInfoCommand(Guid Id) : IRequest<bool>;
