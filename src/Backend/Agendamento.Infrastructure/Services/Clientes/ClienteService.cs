using Agendamento.Application.Interfaces.Clientes;
using Agendamento.Application.Models.Clientes;
using Agendamento.Application.Seguranca.Perfis;
using Agendamento.Application.Validators.Clientes;
using Agendamento.Domain.Entities.Clientes;
using Agendamento.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Agendamento.Infrastructure.Services.Clientes;

public sealed class ClienteService : IClienteService
{
    private readonly AppDbContext _context;
    private readonly CriarClienteValidator _criarValidator;
    private readonly AtualizarClienteValidator _atualizarValidator;

    public ClienteService(
        AppDbContext context,
        CriarClienteValidator criarValidator,
        AtualizarClienteValidator atualizarValidator)
    {
        _context = context;
        _criarValidator = criarValidator;
        _atualizarValidator = atualizarValidator;
    }

    public async Task<Guid> CriarAsync(
        Guid empresaId,
        CriarClienteRequest request,
        CancellationToken cancellationToken = default)
    {
        LancarSeHouverErros(_criarValidator.Validar(request));

        var documento = ClienteRegras.NormalizarDocumento(request.Documento);

        await VerificarDocumentoAsync(empresaId, documento, null, cancellationToken);

        var cliente = new Cliente
        {
            Id = Guid.NewGuid(),
            EmpresaId = empresaId,
            TipoPessoa = ParaBanco(request.TipoPessoa),
            Nome = request.Nome.Trim(),
            Telefone = Limpar(request.Telefone),
            Email = Limpar(request.Email),
            Documento = documento,
            DataNascimento = request.DataNascimento,
            Observacoes = Limpar(request.Observacoes),
            Ativo = true,
            DataCadastro = DateTime.UtcNow
        };

        _context.Clientes.Add(cliente);
        await SalvarAsync(cancellationToken);

        return cliente.Id;
    }

    public async Task<ClientePaginadoResponse> ConsultarAsync(
        Guid empresaId,
        Guid usuarioSolicitanteId,
        string? busca,
        bool? ativo,
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default)
    {
        if (pagina < 1)
            throw new ArgumentException("A página deve ser maior que zero.");

        if (tamanhoPagina < 1 || tamanhoPagina > 100)
            throw new ArgumentException("O tamanho da página deve estar entre 1 e 100.");

        var consulta = await ClientesVisiveisAsync(
            empresaId, usuarioSolicitanteId, cancellationToken);

        if (ativo.HasValue)
            consulta = consulta.Where(c => c.Ativo == ativo.Value);

        busca = Limpar(busca);

        if (busca is not null)
        {
            // Permite pesquisar o documento com ou sem máscara.
            var documento = ClienteRegras.NormalizarDocumento(busca) ?? busca;

            consulta = consulta.Where(c =>
                c.Nome.Contains(busca) ||
                (c.Email != null && c.Email.Contains(busca)) ||
                (c.Telefone != null && c.Telefone.Contains(busca)) ||
                (c.Documento != null && c.Documento.Contains(documento)));
        }

        var total = await consulta.CountAsync(cancellationToken);

        var itens = await consulta
            .OrderBy(c => c.Nome)
            .ThenBy(c => c.Id)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .Select(c => new ClienteListaItemResponse
            {
                Id = c.Id,
                TipoPessoa = c.TipoPessoa == "F"
                    ? ClienteRegras.PessoaFisica
                    : ClienteRegras.PessoaJuridica,
                Nome = c.Nome,
                Telefone = c.Telefone,
                Email = c.Email,
                Documento = c.Documento,
                Ativo = c.Ativo,
                DataCadastro = c.DataCadastro
            })
            .ToListAsync(cancellationToken);

        return new ClientePaginadoResponse
        {
            Pagina = pagina,
            TamanhoPagina = tamanhoPagina,
            TotalRegistros = total,
            TotalPaginas = (int)Math.Ceiling(total / (double)tamanhoPagina),
            Itens = itens
        };
    }

    public async Task<ClienteDetalheResponse?> ConsultarPorIdAsync(
        Guid empresaId,
        Guid usuarioSolicitanteId,
        Guid clienteId,
        CancellationToken cancellationToken = default)
    {
        var consulta = await ClientesVisiveisAsync(
            empresaId, usuarioSolicitanteId, cancellationToken);

        return await consulta
            .Where(c => c.Id == clienteId)
            .Select(c => new ClienteDetalheResponse
            {
                Id = c.Id,
                TipoPessoa = c.TipoPessoa == "F"
                    ? ClienteRegras.PessoaFisica
                    : ClienteRegras.PessoaJuridica,
                Nome = c.Nome,
                Telefone = c.Telefone,
                Email = c.Email,
                Documento = c.Documento,
                DataNascimento = c.DataNascimento,
                Observacoes = c.Observacoes,
                Ativo = c.Ativo,
                DataCadastro = c.DataCadastro,
                DataAtualizacao = c.DataAtualizacao
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AtualizarAsync(
        Guid empresaId,
        Guid clienteId,
        AtualizarClienteRequest request,
        CancellationToken cancellationToken = default)
    {
        LancarSeHouverErros(_atualizarValidator.Validar(request));

        var cliente = await ObterAsync(empresaId, clienteId, cancellationToken);
        var documento = ClienteRegras.NormalizarDocumento(request.Documento);

        await VerificarDocumentoAsync(empresaId, documento, clienteId, cancellationToken);

        cliente.TipoPessoa = ParaBanco(request.TipoPessoa);
        cliente.Nome = request.Nome.Trim();
        cliente.Telefone = Limpar(request.Telefone);
        cliente.Email = Limpar(request.Email);
        cliente.Documento = documento;
        cliente.DataNascimento = request.DataNascimento;
        cliente.Observacoes = Limpar(request.Observacoes);
        cliente.DataAtualizacao = DateTime.UtcNow;

        await SalvarAsync(cancellationToken);
    }

    public Task InativarAsync(
        Guid empresaId,
        Guid clienteId,
        CancellationToken cancellationToken = default) =>
        AlterarSituacaoAsync(empresaId, clienteId, false, cancellationToken);

    public Task ReativarAsync(
        Guid empresaId,
        Guid clienteId,
        CancellationToken cancellationToken = default) =>
        AlterarSituacaoAsync(empresaId, clienteId, true, cancellationToken);

    private async Task AlterarSituacaoAsync(
        Guid empresaId,
        Guid clienteId,
        bool ativo,
        CancellationToken cancellationToken)
    {
        var cliente = await ObterAsync(empresaId, clienteId, cancellationToken);

        if (cliente.Ativo == ativo)
            throw new InvalidOperationException(
                ativo ? "O cliente já está ativo." : "O cliente já está inativo.");

        cliente.Ativo = ativo;
        cliente.DataAtualizacao = DateTime.UtcNow;

        await SalvarAsync(cancellationToken);
    }

    // Quem tem apenas o perfil Profissional enxerga somente
    // os clientes que possuem agendamento com ele.
    private async Task<IQueryable<Cliente>> ClientesVisiveisAsync(
        Guid empresaId,
        Guid usuarioId,
        CancellationToken cancellationToken)
    {
        var consulta = _context.Clientes
            .AsNoTracking()
            .Where(c => c.EmpresaId == empresaId);

        var veTodos = await _context.UsuariosPerfis.AnyAsync(up =>
            up.UsuarioEmpresa.UsuarioId == usuarioId &&
            up.UsuarioEmpresa.EmpresaId == empresaId &&
            up.UsuarioEmpresa.Ativo &&
            up.Ativo &&
            up.Perfil.Ativo &&
            (up.Perfil.Codigo == PerfilCodigos.Administrador ||
             up.Perfil.Codigo == PerfilCodigos.Gerente ||
             up.Perfil.Codigo == PerfilCodigos.Atendente),
            cancellationToken);

        if (veTodos)
            return consulta;

        return consulta.Where(c => _context.Agendamentos.Any(a =>
            a.EmpresaId == empresaId &&
            a.ClienteId == c.Id &&
            _context.ProfissionaisUsuarios.Any(pu =>
                pu.EmpresaId == empresaId &&
                pu.UsuarioId == usuarioId &&
                pu.ProfissionalId == a.ProfissionalUnidade.ProfissionalId)));
    }

    private async Task<Cliente> ObterAsync(
        Guid empresaId,
        Guid clienteId,
        CancellationToken cancellationToken) =>
        await _context.Clientes.FirstOrDefaultAsync(
            c => c.EmpresaId == empresaId && c.Id == clienteId,
            cancellationToken)
        ?? throw new KeyNotFoundException("Cliente não encontrado.");

    private async Task VerificarDocumentoAsync(
        Guid empresaId,
        string? documento,
        Guid? ignorarClienteId,
        CancellationToken cancellationToken)
    {
        if (documento is null)
            return;

        var existente = await _context.Clientes
            .AsNoTracking()
            .Where(c =>
                c.EmpresaId == empresaId &&
                c.Documento == documento &&
                c.Id != ignorarClienteId)
            .Select(c => new { c.Ativo })
            .FirstOrDefaultAsync(cancellationToken);

        if (existente is null)
            return;

        throw new InvalidOperationException(existente.Ativo
            ? "Já existe um cliente com este CPF/CNPJ."
            : "Já existe um cliente inativo com este CPF/CNPJ. Reative o cadastro.");
    }

    private async Task SalvarAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        // Dois cadastros simultâneos: o índice único do banco barra o segundo.
        catch (DbUpdateException ex) when (
            ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new InvalidOperationException("Já existe um cliente com este CPF/CNPJ.");
        }
    }

    private static void LancarSeHouverErros(IReadOnlyCollection<string> erros)
    {
        if (erros.Count > 0)
            throw new ArgumentException(string.Join(" ", erros));
    }

    private static string ParaBanco(string tipoPessoa) =>
        ClienteRegras.NormalizarTipoPessoa(tipoPessoa) == ClienteRegras.PessoaFisica
            ? "F"
            : "J";

    private static string? Limpar(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
