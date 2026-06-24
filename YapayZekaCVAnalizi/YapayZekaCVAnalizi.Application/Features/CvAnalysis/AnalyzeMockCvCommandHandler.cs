using GenericRepository;
using MediatR;
using Microsoft.Extensions.Logging;
using YapayZekaCVAnalizi.Application.Features.CvInfo.Commands;
using YapayZekaCVAnalizi.Application.Models;
using YapayZekaCVAnalizi.Application.Services;
using YapayZekaCVAnalizi.Domain.Entities;
using YapayZekaCVAnalizi.Domain.Repositories;

namespace YapayZekaCVAnalizi.Application.Features.CvAnalysis
{
    public sealed class AnalyzeMockCvCommandHandler : IRequestHandler<AnalyzeMockCvCommand, CvAnalysisResponse>
    {
        private readonly ICvAnalysisService _cvAnalysisService;
        private readonly ICvInfoRepository _cvInfoRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        private readonly ILogger<AnalyzeMockCvCommandHandler> _logger;

        public AnalyzeMockCvCommandHandler(
            ICvAnalysisService cvAnalysisService,
            ICvInfoRepository cvInfoRepository,
            IUnitOfWork unitOfWork,
            IMediator mediator,
            ILogger<AnalyzeMockCvCommandHandler> logger)
        {
            _cvAnalysisService = cvAnalysisService;
            _cvInfoRepository = cvInfoRepository;
            _unitOfWork = unitOfWork;
            _mediator = mediator;
            _logger = logger;
        }

        public async Task<CvAnalysisResponse> Handle(AnalyzeMockCvCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _cvAnalysisService.AnalyzeMockAsync(request.Count, cancellationToken) ?? new CvAnalysisResponse();

                // Mock analiz sonuçlarından CvInfo kayıtları oluştur
                if (response.TopCandidates != null && response.TopCandidates.Count > 0)
                {
                    var cvAnalysisId = Guid.NewGuid();
                    var successCount = 0;

                    foreach (var candidate in response.TopCandidates)
                    {
                        try
                        {
                            var command = new CreateCvInfoCommand(
                                FullName: candidate.CandidateName,
                                Email: string.Empty,
                                PhoneNumber: string.Empty,
                                Summary: candidate.ShortEvaluation,
                                UserId: Guid.NewGuid(),
                                CvAnalysisId: cvAnalysisId,
                                AnalysisType: AnalysisType.Mock
                            );

                            await _mediator.Send(command, cancellationToken);
                            successCount++;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning($"Failed to create CvInfo for candidate '{candidate.CandidateName}': {ex.Message}");
                        }
                    }

                    _logger.LogInformation($"Mock analysis: Created {successCount}/{response.TopCandidates.Count} CvInfo records");
                }

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in AnalyzeMockCvCommandHandler: {ex.Message}");
                return new CvAnalysisResponse
                {
                    Status = "error",
                    TopCandidates = []
                };
            }
        }
    }
}
