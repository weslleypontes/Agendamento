
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Agendamento.Application.Interfaces.Autenticacao;
using Agendamento.Infrastructure.Configurations;

using Microsoft.IdentityModel.Tokens;

namespace Agendamento.Infrastructure.Services.Autenticacao;

public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtConfiguration _jwtConfiguration;

    public JwtTokenService(JwtConfiguration jwtConfiguration)
    {
        _jwtConfiguration = jwtConfiguration;
    }

    public string GerarToken(
        IEnumerable<Claim> claims,
        DateTime expiraEmUtc)
    {
        if (expiraEmUtc.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException(
                "A data de expiração deve estar em UTC.",
                nameof(expiraEmUtc));
        }

        var chave = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtConfiguration.SecretKey));

        var credenciais = new SigningCredentials(
            chave,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtConfiguration.Issuer,
            audience: _jwtConfiguration.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiraEmUtc,
            signingCredentials: credenciais);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
