
using System.Security.Claims;

namespace Agendamento.Application.Interfaces.Autenticacao;

public interface IJwtTokenService
{
    string GerarToken(
        IEnumerable<Claim> claims,
        DateTime expiraEmUtc);
}
