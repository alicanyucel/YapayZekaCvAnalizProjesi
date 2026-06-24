using MediatR;
using TS.Result;

namespace YapayZekaCVAnalizi.Application.Features.Auth.Login
{
    public sealed record LoginCommand(
        string EmailOrUserName,
        string Password) : IRequest<Result<LoginCommandResponse>>;
}
