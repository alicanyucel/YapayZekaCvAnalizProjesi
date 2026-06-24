using YapayZekaCVAnalizi.Application.Features.Auth.Login;
using YapayZekaCVAnalizi.Domain.Entities;

namespace YapayZekaCVAnalizi.Application.Services
{
    public interface IJwtProvider
    {
        Task<LoginCommandResponse> CreateToken(AppUser user);
    }
}
