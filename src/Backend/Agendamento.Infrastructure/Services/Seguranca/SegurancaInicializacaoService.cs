
using System.Data;
using Agendamento.Application.Interfaces.Seguranca;
using Agendamento.Application.Seguranca.Perfis;
using Agendamento.Application.Seguranca.Permissoes;
using Agendamento.Domain.Entities.Seguranca;
using Agendamento.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Agendamento.Infrastructure.Services.Seguranca;

public sealed class SegurancaInicializacaoService
    : ISegurancaInicializacaoService
{
    private readonly AppDbContext _context;

    public SegurancaInicializacaoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task InicializarAsync(
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            await SincronizarPermissoesAsync(cancellationToken);

            var empresasIds = await _context.Empresas
                .AsNoTracking()
                .Select(e => e.Id)
                .ToListAsync(cancellationToken);

            foreach (var empresaId in empresasIds)
            {
                await SincronizarPerfisEmpresaAsync(
                    empresaId,
                    cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task InicializarEmpresaAsync(
        Guid empresaId,
        CancellationToken cancellationToken = default)
    {
        ValidarEmpresaId(empresaId);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            await SincronizarEmpresaInternoAsync(
                empresaId,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task SincronizarEmpresaAsync(
        Guid empresaId,
        CancellationToken cancellationToken = default)
    {
        ValidarEmpresaId(empresaId);

        // A transação é controlada pelo serviço chamador.

        await SincronizarEmpresaInternoAsync(
            empresaId,
            cancellationToken);
    }

    private async Task SincronizarEmpresaInternoAsync(
        Guid empresaId,
        CancellationToken cancellationToken)
    {
        var empresaExiste = await _context.Empresas
            .AnyAsync(
                e => e.Id == empresaId,
                cancellationToken);

        if (!empresaExiste)
        {
            throw new InvalidOperationException(
                "A empresa informada não foi encontrada.");
        }

        await SincronizarPermissoesAsync(cancellationToken);

        await SincronizarPerfisEmpresaAsync(
            empresaId,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static void ValidarEmpresaId(Guid empresaId)
    {
        if (empresaId == Guid.Empty)
        {
            throw new ArgumentException(
                "A empresa informada é inválida.",
                nameof(empresaId));
        }
    }

    private async Task SincronizarPermissoesAsync(
        CancellationToken cancellationToken)
    {
        var permissoesExistentes = await _context.Permissoes
            .ToDictionaryAsync(
                p => p.Codigo,
                cancellationToken);

        var codigosCatalogo = CatalogoPermissoes.Todas
            .Select(p => p.Codigo)
            .ToHashSet();

        foreach (var definicao in CatalogoPermissoes.Todas)
        {
            if (permissoesExistentes.TryGetValue(
                definicao.Codigo,
                out var permissao))
            {
                permissao.Nome = definicao.Nome;
                permissao.Modulo = definicao.Modulo;
                permissao.Descricao = definicao.Descricao;
                permissao.Ativo = true;
            }
            else
            {
                _context.Permissoes.Add(new Permissao
                {
                    Id = Guid.NewGuid(),
                    Codigo = definicao.Codigo,
                    Nome = definicao.Nome,
                    Modulo = definicao.Modulo,
                    Descricao = definicao.Descricao,
                    Ativo = true,
                    DataCadastro = DateTime.UtcNow
                });
            }
        }

        // Inativa permissões que não fazem mais parte do catálogo.
        foreach (var permissao in permissoesExistentes.Values)
        {
            if (!codigosCatalogo.Contains(permissao.Codigo))
            {
                permissao.Ativo = false;
            }
        }
    }

    private async Task SincronizarPerfisEmpresaAsync(
        Guid empresaId,
        CancellationToken cancellationToken)
    {
        var perfisExistentes = await _context.Perfis
            .Where(p => p.EmpresaId == empresaId)
            .ToDictionaryAsync(
                p => p.Codigo,
                cancellationToken);

        var codigosCatalogo = CatalogoPerfis.Todos
            .Select(p => p.Codigo)
            .ToHashSet();

        foreach (var definicao in CatalogoPerfis.Todos)
        {
            if (perfisExistentes.TryGetValue(
                definicao.Codigo,
                out var perfil))
            {
                perfil.Nome = definicao.Nome;
                perfil.Descricao = definicao.Descricao;
                perfil.Ativo = true;
                perfil.PerfilPadrao = definicao.PerfilPadrao;
                perfil.DataAtualizacao = DateTime.UtcNow;
            }
            else
            {
                _context.Perfis.Add(new Perfil
                {
                    Id = Guid.NewGuid(),
                    EmpresaId = empresaId,
                    Codigo = definicao.Codigo,
                    Nome = definicao.Nome,
                    Descricao = definicao.Descricao,
                    Ativo = true,
                    PerfilPadrao = definicao.PerfilPadrao,
                    DataCadastro = DateTime.UtcNow
                });
            }
        }

        // Inativa perfis que não pertencem ao catálogo fixo.
        foreach (var perfil in perfisExistentes.Values)
        {
            if (!codigosCatalogo.Contains(perfil.Codigo))
            {
                perfil.Ativo = false;
                perfil.PerfilPadrao = false;
                perfil.DataAtualizacao = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        await SincronizarVinculosPermissoesAsync(
            empresaId,
            cancellationToken);
    }

    private async Task SincronizarVinculosPermissoesAsync(
        Guid empresaId,
        CancellationToken cancellationToken)
    {
        var perfis = await _context.Perfis
            .Where(p => p.EmpresaId == empresaId)
            .ToDictionaryAsync(
                p => p.Codigo,
                cancellationToken);

        var permissoesExistentes = await _context.Permissoes
            .ToDictionaryAsync(
                p => p.Codigo,
                cancellationToken);

        // A lista ativa é filtrada em memória para considerar
        // alterações ainda não persistidas no contexto.
        var permissoesAtivas = permissoesExistentes
            .Where(p => p.Value.Ativo)
            .ToDictionary(
                p => p.Key,
                p => p.Value);

        var matriz = MatrizPermissoes.Todas
            .ToDictionary(
                m => m.PerfilCodigo,
                m => m.Permissoes);

        var vinculosExistentes = await _context.PerfisPermissoes
            .Where(pp => pp.EmpresaId == empresaId)
            .ToListAsync(cancellationToken);

        var vinculosPorChave = vinculosExistentes
            .ToDictionary(
                pp => (pp.PerfilId, pp.PermissaoId));

        var vinculosDesejados = new HashSet<(Guid PerfilId, Guid PermissaoId)>();

        foreach (var perfilDefinicao in CatalogoPerfis.Todos)
        {
            var perfil = perfis[perfilDefinicao.Codigo];

            IEnumerable<string> codigosDesejados;

            if (perfilDefinicao.Codigo == PerfilCodigos.Administrador)
            {
                codigosDesejados = permissoesAtivas.Keys;
            }
            else
            {
                codigosDesejados = matriz[perfilDefinicao.Codigo];
            }

            foreach (var codigo in codigosDesejados)
            {
                if (!permissoesExistentes.TryGetValue(
                    codigo,
                    out var permissao))
                {
                    throw new InvalidOperationException(
                        $"A permissão '{codigo}' não existe no catálogo.");
                }

                // Permissões inativas não são concedidas.
                if (!permissao.Ativo)
                {
                    continue;
                }

                var chave = (perfil.Id, permissao.Id);

                vinculosDesejados.Add(chave);

                if (vinculosPorChave.TryGetValue(
                    chave,
                    out var vinculo))
                {
                    vinculo.Ativo = true;
                }
                else
                {
                    var novoVinculo = new PerfilPermissao
                    {
                        Id = Guid.NewGuid(),
                        EmpresaId = empresaId,
                        PerfilId = perfil.Id,
                        PermissaoId = permissao.Id,
                        Ativo = true,
                        DataVinculo = DateTime.UtcNow
                    };

                    _context.PerfisPermissoes.Add(novoVinculo);
                    vinculosPorChave.Add(chave, novoVinculo);
                }
            }
        }

        // Desativa vínculos que não pertencem mais à matriz
        // ou que pertencem a perfis fora do catálogo ativo.
        foreach (var vinculo in vinculosExistentes)
        {
            vinculo.Ativo = vinculosDesejados.Contains(
                (vinculo.PerfilId, vinculo.PermissaoId));
        }
    }
}
