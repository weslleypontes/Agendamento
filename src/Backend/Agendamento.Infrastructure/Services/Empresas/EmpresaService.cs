
using System.Data;
using Agendamento.Application.Interfaces.Empresas;
using Agendamento.Application.Interfaces.Seguranca;
using Agendamento.Application.Models.Empresas;
using Agendamento.Application.Validators.Empresas;
using Agendamento.Domain.Entities.Empresas;
using Agendamento.Domain.Entities.Seguranca;
using Agendamento.Infrastructure.Data;
using Agendamento.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Agendamento.Infrastructure.Services.Empresas;

public sealed class EmpresaService : IEmpresaService
{
    private const string CodigoPerfilAdministrador = "ADMINISTRADOR";

    private readonly AppDbContext _context;
    private readonly ISegurancaInicializacaoService _segurancaService;
    private readonly CriarEmpresaValidator _validator;
    private readonly UserManager<UsuarioIdentity> _userManager;

    public EmpresaService(
        AppDbContext context,
        ISegurancaInicializacaoService segurancaService,
        CriarEmpresaValidator validator,
        UserManager<UsuarioIdentity> userManager)
    {
        _context = context;
        _segurancaService = segurancaService;
        _validator = validator;
        _userManager = userManager;
    }

    public async Task<Empresa> CriarAsync(
        CriarEmpresaRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var erros = _validator.Validar(request);

        if (erros.Count > 0)
        {
            throw new ArgumentException(
                string.Join(Environment.NewLine, erros),
                nameof(request));
        }

        ValidarFusoHorario(request.PrimeiraUnidade.FusoHorario);

        var documentoEmpresa = NormalizarDocumento(request.Cnpj);

        var documentoUnidade = string.IsNullOrWhiteSpace(
            request.PrimeiraUnidade.Cnpj)
                ? null
                : NormalizarDocumento(request.PrimeiraUnidade.Cnpj);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            // Verifica duplicidade da empresa.
            var empresaJaExiste = await _context.Empresas
                .AnyAsync(
                    e => e.Cnpj == documentoEmpresa,
                    cancellationToken);

            if (empresaJaExiste)
            {
                throw new InvalidOperationException(
                    "Já existe uma empresa cadastrada com esse CPF/CNPJ.");
            }

            // Verifica duplicidade da unidade.
            // A verificação é independente da tabela Empresa.
            if (documentoUnidade is not null)
            {
                var unidadeJaExiste = await _context.Unidades
                    .AnyAsync(
                        u => u.Cnpj == documentoUnidade,
                        cancellationToken);

                if (unidadeJaExiste)
                {
                    throw new InvalidOperationException(
                        "Já existe uma unidade cadastrada com esse CPF/CNPJ.");
                }
            }

            var agora = DateTime.UtcNow;

            // Empresa
            var empresa = new Empresa
            {
                Id = Guid.NewGuid(),
                RazaoSocial = request.RazaoSocial.Trim(),
                NomeFantasia = request.NomeFantasia.Trim(),
                Cnpj = documentoEmpresa,
                Email = NormalizarTexto(request.Email),
                Telefone = NormalizarTexto(request.Telefone),
                Ativa = true,
                DataCadastro = agora
            };

            // Primeira unidade
            var unidadeRequest = request.PrimeiraUnidade;

            var unidade = new Unidade
            {
                Id = Guid.NewGuid(),
                EmpresaId = empresa.Id,
                Nome = unidadeRequest.Nome.Trim(),
                Cnpj = documentoUnidade,
                Telefone = NormalizarTexto(unidadeRequest.Telefone),
                Email = NormalizarTexto(unidadeRequest.Email),
                Cep = NormalizarTexto(unidadeRequest.Cep),
                Logradouro = NormalizarTexto(unidadeRequest.Logradouro),
                Numero = NormalizarTexto(unidadeRequest.Numero),
                Complemento = NormalizarTexto(unidadeRequest.Complemento),
                Bairro = NormalizarTexto(unidadeRequest.Bairro),
                Cidade = NormalizarTexto(unidadeRequest.Cidade),
                Estado = NormalizarTexto(unidadeRequest.Estado)?.ToUpperInvariant(),
                FusoHorario = unidadeRequest.FusoHorario.Trim(),
                Ativa = true,
                DataCadastro = agora
            };

            // Configuração inicial de agendamento
            var configuracao = new ConfiguracaoAgendamento
            {
                Id = Guid.NewGuid(),
                UnidadeId = unidade.Id,
                AntecedenciaMinimaHoras = 0,
                AntecedenciaMaximaDias = 90,
                IntervaloEntreAtendimentosMinutos = 0,
                PermiteAgendamentoMesmoDia = true,
                PrazoCancelamentoHoras = 0,
                PermiteReagendamento = true,
                PrazoReagendamentoHoras = 0,
                ConfirmacaoAutomatica = false
            };

            _context.Empresas.Add(empresa);
            _context.Unidades.Add(unidade);
            _context.ConfiguracoesAgendamento.Add(configuracao);

            await _context.SaveChangesAsync(cancellationToken);

            // Sincroniza o catálogo de permissões e os quatro perfis fixos.
            await _segurancaService.SincronizarEmpresaAsync(
                empresa.Id,
                cancellationToken);

            // Cria o usuário administrador pelo ASP.NET Core Identity.
            var usuario = new UsuarioIdentity
            {
                Id = Guid.NewGuid(),
                Nome = request.NomeAdministrador.Trim(),
                UserName = request.EmailAdministrador.Trim(),
                Email = request.EmailAdministrador.Trim(),
                Ativo = true,
                DataCadastro = agora
            };

            var resultadoCriacao = await _userManager.CreateAsync(
                usuario,
                request.SenhaAdministrador);

            if (!resultadoCriacao.Succeeded)
            {
                var mensagens = resultadoCriacao.Errors
                    .Select(e => e.Description);

                throw new InvalidOperationException(
                    "Não foi possível criar o usuário administrador: " +
                    string.Join(" ", mensagens));
            }

            // Vínculo do usuário com a empresa.
            var usuarioEmpresa = new UsuarioEmpresa
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuario.Id,
                EmpresaId = empresa.Id,
                Ativo = true,
                AcessoTodasUnidades = true,
                DataVinculo = agora
            };

            // Vínculo do usuário com a primeira unidade.
            var usuarioUnidade = new UsuarioUnidade
            {
                Id = Guid.NewGuid(),
                EmpresaId = empresa.Id,
                UsuarioEmpresaId = usuarioEmpresa.Id,
                UnidadeId = unidade.Id,
                Ativo = true
            };

            // Localiza o perfil Administrador criado na sincronização.
            var perfilAdministrador = await _context.Perfis
                .FirstOrDefaultAsync(
                    p => p.EmpresaId == empresa.Id
                         && p.Codigo == CodigoPerfilAdministrador
                         && p.Ativo,
                    cancellationToken);

            if (perfilAdministrador is null)
            {
                throw new InvalidOperationException(
                    "O perfil Administrador não foi encontrado na empresa.");
            }

            // Atribui o perfil Administrador ao usuário.
            var usuarioPerfil = new UsuarioPerfil
            {
                Id = Guid.NewGuid(),
                EmpresaId = empresa.Id,
                UsuarioEmpresaId = usuarioEmpresa.Id,
                PerfilId = perfilAdministrador.Id,
                Ativo = true,
                DataVinculo = agora
            };

            _context.UsuariosEmpresas.Add(usuarioEmpresa);
            _context.UsuariosUnidades.Add(usuarioUnidade);
            _context.UsuariosPerfis.Add(usuarioPerfil);

            await _context.SaveChangesAsync(cancellationToken);

            // Confirma todas as operações.
            await transaction.CommitAsync(cancellationToken);

            return empresa;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static string NormalizarDocumento(string documento)
    {
        return new string(
            documento.Where(char.IsDigit).ToArray());
    }

    private static string? NormalizarTexto(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor)
            ? null
            : valor.Trim();
    }

    private static void ValidarFusoHorario(string fusoHorario)
    {
        try
        {
            _ = TimeZoneInfo.FindSystemTimeZoneById(
                fusoHorario.Trim());
        }
        catch (TimeZoneNotFoundException)
        {
            throw new ArgumentException(
                "O fuso horário informado não é válido.",
                nameof(fusoHorario));
        }
        catch (InvalidTimeZoneException)
        {
            throw new ArgumentException(
                "O fuso horário informado está inválido.",
                nameof(fusoHorario));
        }
    }
}
