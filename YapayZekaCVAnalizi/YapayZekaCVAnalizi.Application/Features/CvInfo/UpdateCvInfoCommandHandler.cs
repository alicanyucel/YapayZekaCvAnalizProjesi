using AutoMapper;
using GenericRepository;
using MediatR;
using YapayZekaCVAnalizi.Application.DTOs;
using YapayZekaCVAnalizi.Domain.Repositories;

namespace YapayZekaCVAnalizi.Application.Features.CvInfo.Commands;

internal sealed class UpdateCvInfoCommandHandler : IRequestHandler<UpdateCvInfoCommand, CvInfoDto>
{
    private readonly ICvInfoRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCvInfoCommandHandler(ICvInfoRepository repository, IMapper mapper, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<CvInfoDto> Handle(UpdateCvInfoCommand request, CancellationToken cancellationToken)
    {
        var cvInfo = await _repository.GetByExpressionAsync(x => x.Id == request.Id, cancellationToken);
        if (cvInfo is null)
            throw new InvalidOperationException($"CvInfo with id {request.Id} not found");

        cvInfo.FullName = request.FullName;
        cvInfo.Email = request.Email;
        cvInfo.PhoneNumber = request.PhoneNumber;
        cvInfo.Summary = request.Summary;
        cvInfo.UpdatedAt = DateTime.UtcNow;

        _repository.Update(cvInfo);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CvInfoDto>(cvInfo);
    }
}
