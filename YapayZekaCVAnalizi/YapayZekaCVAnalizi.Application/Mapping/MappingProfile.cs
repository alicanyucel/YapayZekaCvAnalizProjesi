using AutoMapper;
using YapayZekaCVAnalizi.Application.DTOs;
using YapayZekaCVAnalizi.Domain.Entities;

namespace YapayZekaCVAnalizi.Application.Mapping
{
    public sealed class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CvAnalysis, CvAnalysisDto>().ReverseMap();
            CreateMap<CvCandidate, CvCandidateDto>().ReverseMap();
            CreateMap<DetailedScore, DetailedScoresDto>().ReverseMap();
            CreateMap<CvInfo, CvInfoDto>().ReverseMap();
        }
    }
}
