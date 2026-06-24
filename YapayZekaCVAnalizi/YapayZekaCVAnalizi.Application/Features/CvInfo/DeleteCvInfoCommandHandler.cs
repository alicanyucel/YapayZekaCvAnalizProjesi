using GenericRepository;
using MediatR;
using YapayZekaCVAnalizi.Domain.Repositories;

namespace YapayZekaCVAnalizi.Application.Features.CvInfo.Commands;

internal sealed class DeleteCvInfoCommandHandler : IRequestHandler<DeleteCvInfoCommand, bool>
{
    private readonly ICvInfoRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCvInfoCommandHandler(ICvInfoRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteCvInfoCommand request, CancellationToken cancellationToken)
    {
        var cvInfo = await _repository.GetByExpressionAsync(x => x.Id == request.Id, cancellationToken);
        if (cvInfo is null)
            return false;

        _repository.Delete(cvInfo);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
