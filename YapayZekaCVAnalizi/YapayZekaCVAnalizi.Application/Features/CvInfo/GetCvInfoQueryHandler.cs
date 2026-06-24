using AutoMapper;
using MediatR;
using YapayZekaCVAnalizi.Application.DTOs;
using YapayZekaCVAnalizi.Domain.Repositories;

namespace YapayZekaCVAnalizi.Application.Features.CvInfo.Queries;

internal sealed class GetCvInfoQueryHandler : IRequestHandler<GetCvInfoQuery, CvInfoDto?>
{
    private readonly ICvInfoRepository _repository;
    private readonly IMapper _mapper;

    public GetCvInfoQueryHandler(ICvInfoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CvInfoDto?> Handle(GetCvInfoQuery request, CancellationToken cancellationToken)
    {
        var cvInfo = await _repository.GetByExpressionAsync(x => x.Id == request.Id, cancellationToken);
        return cvInfo is null ? null : _mapper.Map<CvInfoDto>(cvInfo);
    }
}
