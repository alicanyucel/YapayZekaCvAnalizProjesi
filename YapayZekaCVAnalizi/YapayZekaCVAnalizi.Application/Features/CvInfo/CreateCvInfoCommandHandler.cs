using AutoMapper;
using GenericRepository;
using MediatR;
using YapayZekaCVAnalizi.Application.DTOs;
using YapayZekaCVAnalizi.Domain.Repositories;

namespace YapayZekaCVAnalizi.Application.Features.CvInfo.Commands;

internal sealed class CreateCvInfoCommandHandler : IRequestHandler<CreateCvInfoCommand, CvInfoDto>
{
    private readonly ICvInfoRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCvInfoCommandHandler(ICvInfoRepository repository, IMapper mapper, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<CvInfoDto> Handle(CreateCvInfoCommand request, CancellationToken cancellationToken)
    {
        var cvInfo = new Domain.Entities.CvInfo
        {
            FullName = request.FullName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Summary = request.Summary,
            UserId = request.UserId,
            CvAnalysisId = request.CvAnalysisId,
            AnalysisType = request.AnalysisType
        };

        await _repository.AddAsync(cvInfo, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CvInfoDto>(cvInfo);
    }
}
