
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

using Agendamento.Application.Interfaces.Autenticacao;
using Agendamento.Application.Models.Autenticacao;
using Agendamento.Application.Seguranca.Autenticacao;

using Agendamento.Infrastructure.Configurations;
using Agendamento.Infrastructure.Data;
using Agendamento.Infrastructure.Identity;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Agendamento.Infrastructure.Services.Autenticacao;

public sealed class AutenticacaoService : IAutenticacaoService
{
    private readonly AppDbContext _context;
    private readonly UserManager<UsuarioIdentity> _userManager;
    //private readonly SignInManager<UsuarioIdentity> _signInManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtConfiguration _jwtConfiguration;

    public AutenticacaoService(
        AppDbContext context,
        UserManager<UsuarioIdentity> userManager,
        //SignInManager<UsuarioIdentity> signInManager,
        IJwtTokenService jwtTokenService,
        JwtConfiguration jwtConfiguration)
    {
        _context = context;
        _userManager = userManager;
        //_signInManager = signInManager;
        _jwtTokenService = jwtTokenService;
        _jwtConfiguration = jwtConfiguration;
    }

    public async Task<LoginResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Senha) ||
            request.EmpresaId == Guid.Empty ||
            request.UnidadeId == Guid.Empty)
        {
            throw new UnauthorizedAccessException(
                "Não foi possível autenticar o usuário.");
        }

        // Localiza o usuário pelo e-mail.
        var usuario = await _userManager.FindByEmailAsync(
            request.Email.Trim());

        if (usuario is null)
        {
            throw new UnauthorizedAccessException(
                "Não foi possível autenticar o usuário.");
        }

        // Valida a senha e aplica o controle de tentativas.
        // Verifica se o usuário está ativo.
        if (!usuario.Ativo)
        {
            throw new UnauthorizedAccessException(
                "Não foi possível autenticar o usuário.");
        }

        // Verifica se o usuário está bloqueado.
        var usuarioBloqueado = await _userManager.IsLockedOutAsync(usuario);

        if (usuarioBloqueado)
        {
            throw new UnauthorizedAccessException(
                "Não foi possível autenticar o usuário.");
        }

        // Verifica a senha.
        var senhaValida = await _userManager.CheckPasswordAsync(
            usuario,
            request.Senha);

        if (!senhaValida)
        {
            await _userManager.AccessFailedAsync(usuario);

            throw new UnauthorizedAccessException(
                "Não foi possível autenticar o usuário.");
        }

        // Zera o contador de tentativas após login correto.
        await _userManager.ResetAccessFailedCountAsync(usuario);

        // Verifica o vínculo ativo do usuário com a empresa.
        var acessoEmpresa = await _context.UsuariosEmpresas
            .Where(ue =>
                ue.UsuarioId == usuario.Id &&
                ue.EmpresaId == request.EmpresaId &&
                ue.Ativo &&
                ue.Empresa.Ativa)
            .Select(ue => new
            {
                ue.Id,
                ue.AcessoTodasUnidades
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (acessoEmpresa is null)
        {
            throw new UnauthorizedAccessException(
                "Não foi possível autenticar o usuário.");
        }

        // Verifica se a unidade pertence à empresa e está ativa.
        var unidadeAtiva = await _context.Unidades
            .AnyAsync(u =>
                u.Id == request.UnidadeId &&
                u.EmpresaId == request.EmpresaId &&
                u.Ativa,
                cancellationToken);

        if (!unidadeAtiva)
        {
            throw new UnauthorizedAccessException(
                "Não foi possível autenticar o usuário.");
        }

        // Verifica o vínculo específico com a unidade,
        // quando o usuário não possui acesso a todas.
        if (!acessoEmpresa.AcessoTodasUnidades)
        {
            var possuiAcessoUnidade = await _context.UsuariosUnidades
                .AnyAsync(uu =>
                    uu.EmpresaId == request.EmpresaId &&
                    uu.UsuarioEmpresaId == acessoEmpresa.Id &&
                    uu.UnidadeId == request.UnidadeId &&
                    uu.Ativo,
                    cancellationToken);

            if (!possuiAcessoUnidade)
            {
                throw new UnauthorizedAccessException(
                    "Não foi possível autenticar o usuário.");
            }
        }

        // Atualiza o último acesso.
        usuario.UltimoAcesso = DateTime.UtcNow;

        var resultadoAtualizacao = await _userManager.UpdateAsync(usuario);

        if (!resultadoAtualizacao.Succeeded)
        {
            throw new InvalidOperationException(
                "Não foi possível atualizar os dados do usuário.");
        }

        // Define a expiração do token.
        var agoraUtc = DateTime.UtcNow;

        var expiraEmUtc = agoraUtc.AddMinutes(
            _jwtConfiguration.ExpirationMinutes);

        // Monta as informações do token.
        var claims = new List<Claim>
        {
            new(
                JwtRegisteredClaimNames.Sub,
                usuario.Id.ToString()),

            new(
                JwtRegisteredClaimNames.Email,
                usuario.Email ?? request.Email.Trim()),

            new(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()),

            new(
                ClaimsPersonalizadas.Nome,
                usuario.Nome),

            new(
                ClaimsPersonalizadas.EmpresaId,
                request.EmpresaId.ToString()),

            new(
                ClaimsPersonalizadas.UnidadeId,
                request.UnidadeId.ToString())
        };

        // Gera o JWT.
        var token = _jwtTokenService.GerarToken(
            claims,
            expiraEmUtc);

        // Retorna os dados da autenticação.
        return new LoginResponse
        {
            AccessToken = token,
            TokenType = "Bearer",
            ExpiresIn = _jwtConfiguration.ExpirationMinutes * 60,
            ExpiraEmUtc = expiraEmUtc,
            UsuarioId = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email ?? request.Email.Trim(),
            EmpresaId = request.EmpresaId,
            UnidadeId = request.UnidadeId
        };
    }
}
