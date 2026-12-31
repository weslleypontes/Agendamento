
using System.Data;
using Agendamento.Application.Interfaces.Usuarios;
using Agendamento.Application.Models.Usuarios;
using Agendamento.Application.Seguranca.Perfis;
using Agendamento.Application.Validators.Usuarios;
using Agendamento.Domain.Entities.Profissionais;
using Agendamento.Domain.Entities.Seguranca;
using Agendamento.Infrastructure.Data;
using Agendamento.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Agendamento.Infrastructure.Services.Usuarios;

public sealed class UsuarioService : IUsuarioService
{
    private readonly AppDbContext _context;
    private readonly UserManager<UsuarioIdentity> _userManager;
    private readonly CriarUsuarioValidator _validator;

    private readonly AtualizarUsuarioValidator _atualizarValidator;

    public UsuarioService(
        AppDbContext context,
        UserManager<UsuarioIdentity> userManager,
        CriarUsuarioValidator validator,
        AtualizarUsuarioValidator atualizarValidator)
    {
        _context = context;
        _userManager = userManager;
        _validator = validator;
        _atualizarValidator = atualizarValidator;
    }

    public async Task<Guid> CriarAsync(
        Guid empresaId,
        Guid usuarioSolicitanteId,
        CriarUsuarioRequest request,
        CancellationToken cancellationToken = default)
    {
        var erros = _validator.Validar(request);

        if (erros.Count > 0)
            throw new ArgumentException(string.Join(" ", erros));

        if (empresaId == Guid.Empty)
            throw new ArgumentException("A empresa informada é inválida.");

        if (usuarioSolicitanteId == Guid.Empty)
            throw new ArgumentException("O usuário solicitante é inválido.");

        await using var transacao =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            // Verifica se a empresa existe.
            var empresaExiste = await _context.Empresas
                .AnyAsync(
                    e => e.Id == empresaId,
                    cancellationToken);

            if (!empresaExiste)
                throw new InvalidOperationException(
                    "A empresa informada não foi encontrada.");

            // Verifica se o e-mail já existe no Identity.
            var email = request.Email.Trim();

            var usuarioExistente =
                await _userManager.FindByEmailAsync(email);

            if (usuarioExistente is not null)
                throw new InvalidOperationException(
                    "Este e-mail já está sendo utilizado por outro usuário.");

            // Busca as unidades da empresa.
            var unidades = await _context.Unidades
                .Where(u =>
                    u.EmpresaId == empresaId &&
                    request.UnidadesIds.Contains(u.Id) &&
                    u.Ativa)
                .ToListAsync(cancellationToken);

            if (unidades.Count != request.UnidadesIds.Count)
                throw new InvalidOperationException(
                    "Uma ou mais unidades não foram encontradas, " +
                    "não pertencem à empresa ou estão inativas.");

            // Busca os perfis da empresa.
            var perfis = await _context.Perfis
                .Where(p =>
                    p.EmpresaId == empresaId &&
                    request.PerfisIds.Contains(p.Id) &&
                    p.Ativo)
                .ToListAsync(cancellationToken);

            if (perfis.Count != request.PerfisIds.Count)
                throw new InvalidOperationException(
                    "Um ou mais perfis não foram encontrados, " +
                    "não pertencem à empresa ou estão inativos.");

            // Verifica se foi solicitado o perfil Profissional.
            var possuiPerfilProfissional = perfis.Any(
                p => p.Codigo == PerfilCodigos.Profissional);

            if (possuiPerfilProfissional && !request.ProfissionalId.HasValue)
                throw new InvalidOperationException(
                    "É obrigatório informar um profissional " +
                    "ao atribuir o perfil Profissional.");

            if (!possuiPerfilProfissional && request.ProfissionalId.HasValue)
                throw new InvalidOperationException(
                    "Não informe um profissional quando o perfil " +
                    "Profissional não estiver selecionado.");

            // A atribuição do perfil Administrador exige
            // que o solicitante já seja Administrador da empresa.
            var possuiPerfilAdministrador = perfis.Any(
                p => p.Codigo == PerfilCodigos.Administrador);

            if (possuiPerfilAdministrador)
            {
                var solicitanteEhAdministrador =
                    await _context.UsuariosPerfis.AnyAsync(up =>
                        up.UsuarioEmpresa.UsuarioId == usuarioSolicitanteId &&
                        up.UsuarioEmpresa.EmpresaId == empresaId &&
                        up.UsuarioEmpresa.Ativo &&
                        up.Ativo &&
                        up.Perfil.Ativo &&
                        up.Perfil.Codigo == PerfilCodigos.Administrador,
                        cancellationToken);

                if (!solicitanteEhAdministrador)
                    throw new UnauthorizedAccessException(
                        "Somente um Administrador da empresa pode " +
                        "atribuir o perfil Administrador.");
            }

            Profissional? profissional = null;

            if (possuiPerfilProfissional)
            {
                profissional = await _context.Profissionais
                    .FirstOrDefaultAsync(p =>
                        p.Id == request.ProfissionalId!.Value &&
                        p.EmpresaId == empresaId &&
                        p.Ativo,
                        cancellationToken);

                if (profissional is null)
                    throw new InvalidOperationException(
                        "O profissional informado não foi encontrado, " +
                        "não pertence à empresa ou está inativo.");

                // O profissional precisa estar vinculado a todas
                // as unidades selecionadas para o novo usuário.
                var unidadesProfissional = await _context.ProfissionaisUnidades
                    .Where(pu =>
                        pu.EmpresaId == empresaId &&
                        pu.ProfissionalId == profissional.Id &&
                        pu.Ativo &&
                        request.UnidadesIds.Contains(pu.UnidadeId))
                    .Select(pu => pu.UnidadeId)
                    .Distinct()
                    .CountAsync(cancellationToken);

                if (unidadesProfissional != request.UnidadesIds.Count)
                    throw new InvalidOperationException(
                        "O profissional precisa estar vinculado a todas " +
                        "as unidades selecionadas para o usuário.");

                var profissionalJaPossuiUsuario =
                    await _context.ProfissionaisUsuarios.AnyAsync(pu =>
                        pu.EmpresaId == empresaId &&
                        pu.ProfissionalId == profissional.Id,
                        cancellationToken);

                if (profissionalJaPossuiUsuario)
                    throw new InvalidOperationException(
                        "Este profissional já possui um usuário vinculado.");
            }

            // Cria a identidade do usuário.
            var usuario = new UsuarioIdentity
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome.Trim(),
                Email = email,
                UserName = email,
                EmailConfirmed = false,
                Ativo = true,
                DataCadastro = DateTime.UtcNow
            };

            var resultadoIdentity =
                await _userManager.CreateAsync(usuario, request.Senha);

            if (!resultadoIdentity.Succeeded)
            {
                var errosIdentity = string.Join(
                    " ",
                    resultadoIdentity.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Não foi possível cadastrar o usuário: {errosIdentity}");
            }

            // Cria o vínculo do usuário com a empresa.
            var usuarioEmpresa = new UsuarioEmpresa
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuario.Id,
                EmpresaId = empresaId,
                Ativo = true,
                AcessoTodasUnidades = false,
                DataVinculo = DateTime.UtcNow
            };

            _context.UsuariosEmpresas.Add(usuarioEmpresa);

            // Cria os vínculos com as unidades selecionadas.
            foreach (var unidade in unidades)
            {
                _context.UsuariosUnidades.Add(new UsuarioUnidade
                {
                    Id = Guid.NewGuid(),
                    EmpresaId = empresaId,
                    UsuarioEmpresaId = usuarioEmpresa.Id,
                    UnidadeId = unidade.Id,
                    Ativo = true
                });
            }

            // Cria os vínculos com os perfis selecionados.
            foreach (var perfil in perfis)
            {
                _context.UsuariosPerfis.Add(new UsuarioPerfil
                {
                    Id = Guid.NewGuid(),
                    EmpresaId = empresaId,
                    UsuarioEmpresaId = usuarioEmpresa.Id,
                    PerfilId = perfil.Id,
                    Ativo = true,
                    DataVinculo = DateTime.UtcNow
                });
            }

            // Vincula o usuário ao profissional, quando aplicável.
            if (profissional is not null)
            {
                _context.ProfissionaisUsuarios.Add(
                    new ProfissionalUsuario
                    {
                        Id = Guid.NewGuid(),
                        EmpresaId = empresaId,
                        ProfissionalId = profissional.Id,
                        UsuarioId = usuario.Id,
                        DataCadastro = DateTime.UtcNow
                    });
            }

            await _context.SaveChangesAsync(cancellationToken);

            await transacao.CommitAsync(cancellationToken);

            return usuario.Id;
        }
        catch
        {
            await transacao.RollbackAsync(cancellationToken);
            throw;
        }
    }


    public async Task<UsuarioPaginadoResponse> ConsultarAsync(
        Guid empresaId,
        string? busca,
        int pagina = 1,
        int tamanhoPagina = 20,
        CancellationToken cancellationToken = default,
        bool? ativo = null)
    {
        if (empresaId == Guid.Empty)
            throw new ArgumentException("A empresa informada é inválida.");

        if (pagina < 1)
            throw new ArgumentException("A página deve ser maior que zero.");

        if (tamanhoPagina < 1 || tamanhoPagina > 100)
            throw new ArgumentException(
                "O tamanho da página deve estar entre 1 e 100.");

        busca = busca?.Trim();

        // Consulta os vínculos dos usuários com a empresa.
        var consulta = _context.UsuariosEmpresas
            .AsNoTracking()
            .Where(ue => ue.EmpresaId == empresaId);

        // Aplica o filtro opcional de situação.
        if (ativo.HasValue)
        {
            consulta = consulta.Where(ue =>
                ue.Ativo == ativo.Value);
        }

        var usuariosIds = consulta
            .Select(ue => ue.UsuarioId);

        var usuarios = _context.Users
            .AsNoTracking()
            .Where(u => usuariosIds.Contains(u.Id));

        // Aplica a situação da conta Identity.
        if (ativo.HasValue)
        {
            usuarios = usuarios.Where(u =>
                u.Ativo == ativo.Value);
        }

        // Pesquisa por nome ou e-mail.
        if (!string.IsNullOrWhiteSpace(busca))
        {
            usuarios = usuarios.Where(u =>
                u.Nome.Contains(busca) ||
                (u.Email != null && u.Email.Contains(busca)));
        }

        var totalRegistros = await usuarios.CountAsync(
            cancellationToken);

        var totalPaginas = (int)Math.Ceiling(
            totalRegistros / (double)tamanhoPagina);

        var itens = await usuarios
            .OrderBy(u => u.Nome)
            .ThenBy(u => u.Email)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .Select(u => new UsuarioListaItemResponse
            {
                Id = u.Id,
                Nome = u.Nome,
                Email = u.Email ?? string.Empty,
                Ativo = u.Ativo,
                DataCadastro = u.DataCadastro
            })
            .ToListAsync(cancellationToken);

        return new UsuarioPaginadoResponse
        {
            Pagina = pagina,
            TamanhoPagina = tamanhoPagina,
            TotalRegistros = totalRegistros,
            TotalPaginas = totalPaginas,
            Itens = itens
        };
    }


    public async Task<UsuarioDetalheResponse?> ConsultarPorIdAsync(
    Guid empresaId,
    Guid usuarioId,
    CancellationToken cancellationToken = default)
    {
        if (empresaId == Guid.Empty)
            throw new ArgumentException("A empresa informada é inválida.");

        if (usuarioId == Guid.Empty)
            throw new ArgumentException("O usuário informado é inválido.");

        var usuario = await _context.UsuariosEmpresas
            .AsNoTracking()
            .Where(ue =>
                ue.EmpresaId == empresaId &&
                ue.UsuarioId == usuarioId)
            .Select(ue => new
            {
                ue.UsuarioId,
                ue.Ativo,
                ue.AcessoTodasUnidades,

                Nome = _context.Users
                    .Where(u => u.Id == ue.UsuarioId)
                    .Select(u => u.Nome)
                    .FirstOrDefault(),

                Email = _context.Users
                    .Where(u => u.Id == ue.UsuarioId)
                    .Select(u => u.Email)
                    .FirstOrDefault(),

                UsuarioAtivo = _context.Users
                    .Where(u => u.Id == ue.UsuarioId)
                    .Select(u => u.Ativo)
                    .FirstOrDefault(),

                DataCadastro = _context.Users
                    .Where(u => u.Id == ue.UsuarioId)
                    .Select(u => u.DataCadastro)
                    .FirstOrDefault(),

                UltimoAcesso = _context.Users
                    .Where(u => u.Id == ue.UsuarioId)
                    .Select(u => u.UltimoAcesso)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (usuario is null)
            return null;

        var perfis = await _context.UsuariosPerfis
            .AsNoTracking()
            .Where(up =>
                up.UsuarioEmpresa.UsuarioId == usuarioId &&
                up.UsuarioEmpresa.EmpresaId == empresaId)
            .Select(up => new UsuarioPerfilResponse
            {
                PerfilId = up.PerfilId,
                Nome = up.Perfil.Nome,
                Codigo = up.Perfil.Codigo,
                Ativo = up.Ativo && up.Perfil.Ativo
            })
            .OrderBy(p => p.Nome)
            .ToListAsync(cancellationToken);

        var unidades = await _context.UsuariosUnidades
            .AsNoTracking()
            .Where(uu =>
                uu.UsuarioEmpresa.UsuarioId == usuarioId &&
                uu.UsuarioEmpresa.EmpresaId == empresaId)
            .Select(uu => new UsuarioUnidadeResponse
            {
                UnidadeId = uu.UnidadeId,
                Nome = uu.Unidade.Nome,
                Ativa = uu.Unidade.Ativa,
                VinculoAtivo = uu.Ativo
            })
            .OrderBy(u => u.Nome)
            .ToListAsync(cancellationToken);

        var profissional = await _context.ProfissionaisUsuarios
            .AsNoTracking()
            .Where(pu =>
                pu.EmpresaId == empresaId &&
                pu.UsuarioId == usuarioId)
            .Select(pu => new UsuarioProfissionalResponse
            {
                ProfissionalId = pu.ProfissionalId,
                Nome = pu.Profissional.Nome,
                Ativo = pu.Profissional.Ativo
            })
            .FirstOrDefaultAsync(cancellationToken);

        return new UsuarioDetalheResponse
        {
            Id = usuario.UsuarioId,
            Nome = usuario.Nome ?? string.Empty,
            Email = usuario.Email ?? string.Empty,
            Ativo = usuario.UsuarioAtivo,
            DataCadastro = usuario.DataCadastro,
            UltimoAcesso = usuario.UltimoAcesso,
            VinculoEmpresaAtivo = usuario.Ativo,
            AcessoTodasUnidades = usuario.AcessoTodasUnidades,
            Perfis = perfis,
            Unidades = unidades,
            Profissional = profissional
        };
    }

    public async Task AtualizarAsync(
    Guid empresaId,
    Guid usuarioSolicitanteId,
    Guid usuarioId,
    AtualizarUsuarioRequest request,
    CancellationToken cancellationToken = default)
    {
        var erros = _atualizarValidator.Validar(request);

        if (erros.Count > 0)
            throw new ArgumentException(string.Join(" ", erros));

        if (empresaId == Guid.Empty)
            throw new ArgumentException("A empresa informada é inválida.");

        if (usuarioSolicitanteId == Guid.Empty)
            throw new ArgumentException("O usuário solicitante é inválido.");

        if (usuarioId == Guid.Empty)
            throw new ArgumentException("O usuário informado é inválido.");

        await using var transacao =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            // Localiza o vínculo do usuário com a empresa.
            var usuarioEmpresa = await _context.UsuariosEmpresas
                .FirstOrDefaultAsync(ue =>
                    ue.EmpresaId == empresaId &&
                    ue.UsuarioId == usuarioId &&
                    ue.Ativo,
                    cancellationToken);

            if (usuarioEmpresa is null)
                throw new InvalidOperationException(
                    "Usuário não encontrado ou sem vínculo ativo com a empresa.");

            // Localiza a identidade.
            var usuario = await _userManager.FindByIdAsync(
                usuarioId.ToString());

            if (usuario is null)
                throw new InvalidOperationException(
                    "A conta do usuário não foi encontrada.");

            // Busca as unidades selecionadas.
            var unidades = await _context.Unidades
                .Where(u =>
                    u.EmpresaId == empresaId &&
                    request.UnidadesIds.Contains(u.Id) &&
                    u.Ativa)
                .ToListAsync(cancellationToken);

            if (unidades.Count != request.UnidadesIds.Count)
                throw new InvalidOperationException(
                    "Uma ou mais unidades não foram encontradas, " +
                    "não pertencem à empresa ou estão inativas.");

            // Busca os perfis selecionados.
            var perfis = await _context.Perfis
                .Where(p =>
                    p.EmpresaId == empresaId &&
                    request.PerfisIds.Contains(p.Id) &&
                    p.Ativo)
                .ToListAsync(cancellationToken);

            if (perfis.Count != request.PerfisIds.Count)
                throw new InvalidOperationException(
                    "Um ou mais perfis não foram encontrados, " +
                    "não pertencem à empresa ou estão inativos.");

            // Verifica os perfis atuais.
            var perfisAtuais = await _context.UsuariosPerfis
                .Where(up =>
                    up.UsuarioEmpresaId == usuarioEmpresa.Id)
                .ToListAsync(cancellationToken);

            var perfilAdministrador = await _context.Perfis
                .FirstOrDefaultAsync(p =>
                    p.EmpresaId == empresaId &&
                    p.Codigo == PerfilCodigos.Administrador,
                    cancellationToken);

            var possuiAdministradorAtual = perfisAtuais.Any(up =>
                up.Ativo &&
                up.PerfilId == perfilAdministrador?.Id);

            var desejaAdministrador = perfis.Any(p =>
                p.Codigo == PerfilCodigos.Administrador);

            // Verifica se o solicitante é administrador.
            var solicitanteEhAdministrador =
                await _context.UsuariosPerfis.AnyAsync(up =>
                    up.UsuarioEmpresa.UsuarioId == usuarioSolicitanteId &&
                    up.UsuarioEmpresa.EmpresaId == empresaId &&
                    up.UsuarioEmpresa.Ativo &&
                    up.Ativo &&
                    up.Perfil.Ativo &&
                    up.Perfil.Codigo == PerfilCodigos.Administrador,
                    cancellationToken);

            // Somente administrador pode atribuir ou alterar
            // um perfil de administrador.
            if ((possuiAdministradorAtual || desejaAdministrador) &&
                !solicitanteEhAdministrador)
            {
                throw new UnauthorizedAccessException(
                    "Somente um Administrador pode alterar " +
                    "o perfil Administrador.");
            }

            // Impede que o administrador remova o próprio perfil.
            if (usuarioId == usuarioSolicitanteId &&
                possuiAdministradorAtual &&
                !desejaAdministrador)
            {
                throw new InvalidOperationException(
                    "Não é permitido remover o próprio perfil Administrador.");
            }

            // Impede remover o último administrador ativo da empresa.
            if (possuiAdministradorAtual && !desejaAdministrador)
            {
                var quantidadeAdministradores =
                    await _context.UsuariosPerfis
                        .Where(up =>
                            up.UsuarioEmpresa.EmpresaId == empresaId &&
                            up.UsuarioEmpresa.Ativo &&
                            up.Ativo &&
                            up.Perfil.Ativo &&
                            up.Perfil.Codigo == PerfilCodigos.Administrador &&
                            _context.Users.Any(u =>
                                u.Id == up.UsuarioEmpresa.UsuarioId &&
                                u.Ativo))
                        .Select(up => up.UsuarioEmpresa.UsuarioId)
                        .Distinct()
                        .CountAsync(cancellationToken);

                if (quantidadeAdministradores <= 1)
                    throw new InvalidOperationException(
                        "Não é possível remover o último Administrador ativo da empresa.");
            }

            // Verifica a compatibilidade do perfil Profissional.
            var possuiPerfilProfissional = perfis.Any(
                p => p.Codigo == PerfilCodigos.Profissional);

            if (possuiPerfilProfissional && !request.ProfissionalId.HasValue)
                throw new InvalidOperationException(
                    "É obrigatório informar um profissional " +
                    "ao atribuir o perfil Profissional.");

            if (!possuiPerfilProfissional && request.ProfissionalId.HasValue)
                throw new InvalidOperationException(
                    "Não informe um profissional quando o perfil " +
                    "Profissional não estiver selecionado.");

            Profissional? profissional = null;

            if (possuiPerfilProfissional)
            {
                profissional = await _context.Profissionais
                    .FirstOrDefaultAsync(p =>
                        p.Id == request.ProfissionalId!.Value &&
                        p.EmpresaId == empresaId &&
                        p.Ativo,
                        cancellationToken);

                if (profissional is null)
                    throw new InvalidOperationException(
                        "O profissional informado não foi encontrado, " +
                        "não pertence à empresa ou está inativo.");

                var unidadesProfissional =
                    await _context.ProfissionaisUnidades
                        .Where(pu =>
                            pu.EmpresaId == empresaId &&
                            pu.ProfissionalId == profissional.Id &&
                            pu.Ativo &&
                            request.UnidadesIds.Contains(pu.UnidadeId))
                        .Select(pu => pu.UnidadeId)
                        .Distinct()
                        .CountAsync(cancellationToken);

                if (unidadesProfissional != request.UnidadesIds.Count)
                    throw new InvalidOperationException(
                        "O profissional precisa estar vinculado a todas " +
                        "as unidades selecionadas para o usuário.");
            }

            // Localiza eventual vínculo profissional atual.
            var vinculoProfissionalAtual =
                await _context.ProfissionaisUsuarios
                    .FirstOrDefaultAsync(pu =>
                        pu.EmpresaId == empresaId &&
                        pu.UsuarioId == usuarioId,
                        cancellationToken);

            if (profissional is not null)
            {
                var profissionalJaPossuiOutroUsuario =
                    await _context.ProfissionaisUsuarios.AnyAsync(pu =>
                        pu.EmpresaId == empresaId &&
                        pu.ProfissionalId == profissional.Id &&
                        pu.UsuarioId != usuarioId,
                        cancellationToken);

                if (profissionalJaPossuiOutroUsuario)
                    throw new InvalidOperationException(
                        "Este profissional já possui outro usuário vinculado.");
            }

            // Atualiza o nome.
            usuario.Nome = request.Nome.Trim();

            // Atualiza os vínculos de unidades.
            var unidadesAtuais = await _context.UsuariosUnidades
                .Where(uu =>
                    uu.UsuarioEmpresaId == usuarioEmpresa.Id)
                .ToListAsync(cancellationToken);

            foreach (var vinculo in unidadesAtuais)
            {
                vinculo.Ativo = request.UnidadesIds.Contains(
                    vinculo.UnidadeId);
            }

            foreach (var unidade in unidades)
            {
                var vinculoExiste = unidadesAtuais.Any(uu =>
                    uu.UnidadeId == unidade.Id);

                if (!vinculoExiste)
                {
                    _context.UsuariosUnidades.Add(new UsuarioUnidade
                    {
                        Id = Guid.NewGuid(),
                        EmpresaId = empresaId,
                        UsuarioEmpresaId = usuarioEmpresa.Id,
                        UnidadeId = unidade.Id,
                        Ativo = true
                    });
                }
            }

            // Atualiza os vínculos de perfis.
            foreach (var vinculo in perfisAtuais)
            {
                vinculo.Ativo = request.PerfisIds.Contains(
                    vinculo.PerfilId);
            }

            foreach (var perfil in perfis)
            {
                var vinculoExiste = perfisAtuais.Any(up =>
                    up.PerfilId == perfil.Id);

                if (!vinculoExiste)
                {
                    _context.UsuariosPerfis.Add(new UsuarioPerfil
                    {
                        Id = Guid.NewGuid(),
                        EmpresaId = empresaId,
                        UsuarioEmpresaId = usuarioEmpresa.Id,
                        PerfilId = perfil.Id,
                        Ativo = true,
                        DataVinculo = DateTime.UtcNow
                    });
                }
            }

            // Atualiza o vínculo com profissional.
            if (vinculoProfissionalAtual is not null &&
                (profissional is null ||
                 vinculoProfissionalAtual.ProfissionalId != profissional.Id))
            {
                _context.ProfissionaisUsuarios.Remove(
                    vinculoProfissionalAtual);
            }

            if (profissional is not null &&
                (vinculoProfissionalAtual is null ||
                 vinculoProfissionalAtual.ProfissionalId != profissional.Id))
            {
                _context.ProfissionaisUsuarios.Add(
                    new ProfissionalUsuario
                    {
                        Id = Guid.NewGuid(),
                        EmpresaId = empresaId,
                        ProfissionalId = profissional.Id,
                        UsuarioId = usuarioId,
                        DataCadastro = DateTime.UtcNow
                    });
            }

            await _context.SaveChangesAsync(cancellationToken);

            await transacao.CommitAsync(cancellationToken);
        }
        catch
        {
            await transacao.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task InativarAsync(
    Guid empresaId,
    Guid usuarioSolicitanteId,
    Guid usuarioId,
    CancellationToken cancellationToken = default)
    {
        if (empresaId == Guid.Empty)
            throw new ArgumentException("Empresa inválida.");

        if (usuarioSolicitanteId == Guid.Empty)
            throw new ArgumentException("Usuário solicitante inválido.");

        if (usuarioId == Guid.Empty)
            throw new ArgumentException("Usuário inválido.");

        // Impede que o usuário inative a própria conta.
        if (usuarioSolicitanteId == usuarioId)
        {
            throw new InvalidOperationException(
                "Não é permitido inativar a própria conta.");
        }

        await using var transacao =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var usuarioEmpresa = await _context.UsuariosEmpresas
            .FirstOrDefaultAsync(
                ue => ue.EmpresaId == empresaId
                    && ue.UsuarioId == usuarioId
                    && ue.Ativo,
                cancellationToken);

        if (usuarioEmpresa is null)
        {
            throw new InvalidOperationException(
                "Usuário não encontrado ou já inativado nesta empresa.");
        }

        var usuario = await _userManager.FindByIdAsync(
            usuarioId.ToString());

        if (usuario is null)
        {
            throw new InvalidOperationException(
                "Usuário não encontrado.");
        }

        // Verifica se o usuário que será inativado é administrador.
        var perfilAdministrador = await _context.Perfis
            .FirstOrDefaultAsync(
                p => p.EmpresaId == empresaId
                    && p.Codigo == PerfilCodigos.Administrador,
                cancellationToken);

        var usuarioEhAdministrador = perfilAdministrador is not null
            && await _context.UsuariosPerfis.AnyAsync(
                up => up.UsuarioEmpresaId == usuarioEmpresa.Id
                    && up.PerfilId == perfilAdministrador.Id
                    && up.Ativo
                    && up.Perfil.Ativo,
                cancellationToken);

        // Se for o último administrador ativo, bloqueia a operação.
        if (usuarioEhAdministrador)
        {
            var existeOutroAdministradorAtivo =
                await (
                    from up in _context.UsuariosPerfis
                    join ue in _context.UsuariosEmpresas
                        on up.UsuarioEmpresaId equals ue.Id
                    join usuarioIdentity in _context.Users
                        on ue.UsuarioId equals usuarioIdentity.Id
                    where ue.EmpresaId == empresaId
                        && ue.Ativo
                        && ue.UsuarioId != usuarioId
                        && up.Ativo
                        && up.Perfil.Ativo
                        && up.Perfil.Codigo == PerfilCodigos.Administrador
                        && usuarioIdentity.Ativo
                    select usuarioIdentity.Id
                ).AnyAsync(cancellationToken);

            if (!existeOutroAdministradorAtivo)
            {
                throw new InvalidOperationException(
                    "Não é possível inativar o último administrador ativo da empresa.");
            }
        }

        // Inativa a conta global e o vínculo com esta empresa.
        usuario.Ativo = false;
        usuarioEmpresa.Ativo = false;

        await _context.SaveChangesAsync(cancellationToken);

        await transacao.CommitAsync(cancellationToken);
    }

    public async Task ReativarAsync(
    Guid empresaId,
    Guid usuarioSolicitanteId,
    Guid usuarioId,
    CancellationToken cancellationToken = default)
    {
        if (empresaId == Guid.Empty)
            throw new ArgumentException("Empresa inválida.");

        if (usuarioSolicitanteId == Guid.Empty)
            throw new ArgumentException("Usuário solicitante inválido.");

        if (usuarioId == Guid.Empty)
            throw new ArgumentException("Usuário inválido.");

        if (usuarioSolicitanteId == usuarioId)
        {
            throw new InvalidOperationException(
                "Não é permitido reativar a própria conta.");
        }

        await using var transacao =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        // Verifica se o solicitante é administrador ativo da empresa.
        var solicitanteEhAdministrador =
    await (
        from ue in _context.UsuariosEmpresas
        join usuarioIdentity in _context.Users
            on ue.UsuarioId equals usuarioIdentity.Id
        join up in _context.UsuariosPerfis
            on ue.Id equals up.UsuarioEmpresaId
        where ue.EmpresaId == empresaId
            && ue.UsuarioId == usuarioSolicitanteId
            && ue.Ativo
            && usuarioIdentity.Ativo
            && up.Ativo
            && up.Perfil.Ativo
            && up.Perfil.Codigo == PerfilCodigos.Administrador
        select usuarioIdentity.Id
    ).AnyAsync(cancellationToken);

        if (!solicitanteEhAdministrador)
        {
            throw new UnauthorizedAccessException(
                "Somente um administrador ativo pode reativar usuários.");
        }

        // Localiza o vínculo do usuário com a empresa.
        var usuarioEmpresa = await _context.UsuariosEmpresas
            .FirstOrDefaultAsync(
                ue => ue.EmpresaId == empresaId
                    && ue.UsuarioId == usuarioId,
                cancellationToken);

        if (usuarioEmpresa is null)
        {
            throw new InvalidOperationException(
                "Usuário não encontrado nesta empresa.");
        }

        if (usuarioEmpresa.Ativo)
        {
            throw new InvalidOperationException(
                "O usuário já está ativo nesta empresa.");
        }

        var usuario = await _userManager.FindByIdAsync(
            usuarioId.ToString());

        if (usuario is null)
        {
            throw new InvalidOperationException(
                "Conta do usuário não encontrada.");
        }

        // Verifica se a empresa está ativa.
        var empresaAtiva = await _context.Empresas
            .AnyAsync(
                e => e.Id == empresaId && e.Ativa,
                cancellationToken);

        if (!empresaAtiva)
        {
            throw new InvalidOperationException(
                "Não é possível reativar usuários de uma empresa inativa.");
        }

        // Verifica se existe pelo menos uma unidade ativa vinculada.
        var possuiUnidadeAtiva =
            await _context.UsuariosUnidades.AnyAsync(
                uu => uu.UsuarioEmpresaId == usuarioEmpresa.Id
                    && uu.Ativo
                    && uu.Unidade.Ativa,
                cancellationToken);

        if (!possuiUnidadeAtiva)
        {
            throw new InvalidOperationException(
                "O usuário precisa possuir pelo menos uma unidade ativa vinculada.");
        }

        // Verifica se existe pelo menos um perfil ativo vinculado.
        var possuiPerfilAtivo =
            await _context.UsuariosPerfis.AnyAsync(
                up => up.UsuarioEmpresaId == usuarioEmpresa.Id
                    && up.Ativo
                    && up.Perfil.Ativo,
                cancellationToken);

        if (!possuiPerfilAtivo)
        {
            throw new InvalidOperationException(
                "O usuário precisa possuir pelo menos um perfil ativo vinculado.");
        }

        // Reativa a conta e o vínculo empresarial.
        usuario.Ativo = true;
        usuarioEmpresa.Ativo = true;

        await _context.SaveChangesAsync(cancellationToken);

        await transacao.CommitAsync(cancellationToken);
    }
}
