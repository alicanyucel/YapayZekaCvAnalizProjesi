using GenericRepository;
using YapayZekaCVAnalizi.Domain.Entities;
using YapayZekaCVAnalizi.Domain.Repositories;
using YapayZekaCVAnalizi.Infrastructure.Context;

namespace YapayZekaCVAnalizi.Infrastructure.Repositories;

internal sealed class CvInfoRepository : Repository<CvInfo, ApplicationDbContext>, ICvInfoRepository
{
    public CvInfoRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}
