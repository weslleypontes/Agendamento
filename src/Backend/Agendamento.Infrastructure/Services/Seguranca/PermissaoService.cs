
using Agendamento.Application.Interfaces.Seguranca;
using Agendamento.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Agendamento.Infrastructure.Services.Seguranca;

public class PermissaoService : IPermissaoService
{
    private readonly AppDbContext _context;

    public PermissaoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> UsuarioPossuiPermissaoAsync(
        Guid usuarioId,
        Guid empresaId,
        Guid unidadeId,
        string codigoPermissao,
        CancellationToken cancellationToken = default)
    {
        if (usuarioId == Guid.Empty ||
            empresaId == Guid.Empty ||
            unidadeId == Guid.Empty ||
            string.IsNullOrWhiteSpace(codigoPermissao))
        {
            return false;
        }

        // Verifica se o usuário está ativo.
        var usuarioAtivo = await _context.Users
            .AnyAsync(u =>
                u.Id == usuarioId &&
                u.Ativo,
                cancellationToken);

        if (!usuarioAtivo)
            return false;

        // Verifica se a empresa está ativa.
        var empresaAtiva = await _context.Empresas
            .AnyAsync(e =>
                e.Id == empresaId &&
                e.Ativa,
                cancellationToken);

        if (!empresaAtiva)
            return false;

        // Verifica o vínculo do usuário com a empresa.
        var acessoEmpresa = await _context.UsuariosEmpresas
            .Where(ue =>
                ue.UsuarioId == usuarioId &&
                ue.EmpresaId == empresaId &&
                ue.Ativo)
            .Select(ue => new
            {
                ue.Id,
                ue.AcessoTodasUnidades
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (acessoEmpresa is null)
            return false;

        // Verifica se a unidade está ativa e pertence à empresa.
        var unidadeAtiva = await _context.Unidades
            .AnyAsync(u =>
                u.Id == unidadeId &&
                u.EmpresaId == empresaId &&
                u.Ativa,
                cancellationToken);

        if (!unidadeAtiva)
            return false;

        // Verifica o acesso do usuário à unidade.
        if (!acessoEmpresa.AcessoTodasUnidades)
        {
            var possuiAcessoUnidade = await _context.UsuariosUnidades
                .AnyAsync(uu =>
                    uu.EmpresaId == empresaId &&
                    uu.UsuarioEmpresaId == acessoEmpresa.Id &&
                    uu.UnidadeId == unidadeId &&
                    uu.Ativo,
                    cancellationToken);

            if (!possuiAcessoUnidade)
                return false;
        }

        // Verifica se algum perfil ativo do usuário
        // possui a permissão solicitada.
        return await (
            from usuarioPerfil in _context.UsuariosPerfis
            join perfil in _context.Perfis
                on new
                {
                    usuarioPerfil.EmpresaId,
                    usuarioPerfil.PerfilId
                }
                equals new
                {
                    perfil.EmpresaId,
                    PerfilId = perfil.Id
                }
            join perfilPermissao in _context.PerfisPermissoes
                on new
                {
                    usuarioPerfil.EmpresaId,
                    usuarioPerfil.PerfilId
                }
                equals new
                {
                    perfilPermissao.EmpresaId,
                    perfilPermissao.PerfilId
                }
            join permissao in _context.Permissoes
                on perfilPermissao.PermissaoId equals permissao.Id
            where
                usuarioPerfil.EmpresaId == empresaId &&
                usuarioPerfil.UsuarioEmpresaId == acessoEmpresa.Id &&
                usuarioPerfil.Ativo &&
                perfil.Ativo &&
                perfilPermissao.Ativo &&
                permissao.Ativo &&
                permissao.Codigo == codigoPermissao
            select permissao.Id
        ).AnyAsync(cancellationToken);
    }
}
