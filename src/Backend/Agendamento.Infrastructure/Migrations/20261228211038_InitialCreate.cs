using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Agendamento.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Empresa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RazaoSocial = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NomeFantasia = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Cnpj = table.Column<string>(type: "varchar(14)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Telefone = table.Column<string>(type: "varchar(20)", nullable: true),
                    Ativa = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empresa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permissao",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Modulo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissao", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UltimoAcesso = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CategoriaFinanceira",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Tipo = table.Column<byte>(type: "tinyint", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriaFinanceira", x => x.Id);
                    table.UniqueConstraint("AK_CategoriaFinanceira_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.ForeignKey(
                        name: "FK_CategoriaFinanceira_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cliente",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoPessoa = table.Column<string>(type: "char(1)", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Telefone = table.Column<string>(type: "varchar(20)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Documento = table.Column<string>(type: "varchar(14)", nullable: true),
                    DataNascimento = table.Column<DateOnly>(type: "date", nullable: true),
                    Observacoes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cliente", x => x.Id);
                    table.UniqueConstraint("AK_Cliente_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.CheckConstraint("CK_Cliente_Documento", "[Documento] IS NULL OR ([TipoPessoa] = 'F' AND LEN([Documento]) = 11) OR ([TipoPessoa] = 'J' AND LEN([Documento]) = 14)");
                    table.CheckConstraint("CK_Cliente_TipoPessoa", "[TipoPessoa] IN ('F', 'J')");
                    table.ForeignKey(
                        name: "FK_Cliente_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Perfil",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    PerfilPadrao = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Perfil", x => x.Id);
                    table.UniqueConstraint("AK_Perfil_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.ForeignKey(
                        name: "FK_Perfil_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Profissional",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Telefone = table.Column<string>(type: "varchar(20)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Profissional", x => x.Id);
                    table.UniqueConstraint("AK_Profissional_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.ForeignKey(
                        name: "FK_Profissional_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Servico",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PrecoPadrao = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DuracaoPadraoMinutos = table.Column<int>(type: "int", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servico", x => x.Id);
                    table.UniqueConstraint("AK_Servico_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.CheckConstraint("CK_Servico_DuracaoPadraoMinutos", "[DuracaoPadraoMinutos] > 0");
                    table.CheckConstraint("CK_Servico_PrecoPadrao", "[PrecoPadrao] >= 0");
                    table.ForeignKey(
                        name: "FK_Servico_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Unidade",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Cnpj = table.Column<string>(type: "varchar(14)", nullable: true),
                    Telefone = table.Column<string>(type: "varchar(20)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Cep = table.Column<string>(type: "varchar(8)", nullable: true),
                    Logradouro = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Complemento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Bairro = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Cidade = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Estado = table.Column<string>(type: "char(2)", nullable: true),
                    FusoHorario = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ativa = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Unidade", x => x.Id);
                    table.UniqueConstraint("AK_Unidade_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.ForeignKey(
                        name: "FK_Unidade_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_Usuario_UserId",
                        column: x => x.UserId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_Usuario_UserId",
                        column: x => x.UserId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_Usuario_UserId",
                        column: x => x.UserId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AuditoriaEmpresa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CampoAlterado = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ValorAnterior = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ValorNovo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DataAlteracao = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditoriaEmpresa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditoriaEmpresa_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuditoriaEmpresa_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsuarioEmpresa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AcessoTodasUnidades = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DataVinculo = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioEmpresa", x => x.Id);
                    table.UniqueConstraint("AK_UsuarioEmpresa_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.ForeignKey(
                        name: "FK_UsuarioEmpresa_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsuarioEmpresa_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PerfilPermissao",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PerfilId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermissaoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataVinculo = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfilPermissao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PerfilPermissao_Perfil_EmpresaId_PerfilId",
                        columns: x => new { x.EmpresaId, x.PerfilId },
                        principalTable: "Perfil",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PerfilPermissao_Permissao_PermissaoId",
                        column: x => x.PermissaoId,
                        principalTable: "Permissao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProfissionalUsuario",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfissionalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfissionalUsuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfissionalUsuario_Profissional_EmpresaId_ProfissionalId",
                        columns: x => new { x.EmpresaId, x.ProfissionalId },
                        principalTable: "Profissional",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProfissionalUsuario_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProfissionalServico",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfissionalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServicoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrecoPersonalizado = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DuracaoPersonalizadaMinutos = table.Column<int>(type: "int", nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfissionalServico", x => x.Id);
                    table.CheckConstraint("CK_ProfissionalServico_DuracaoPersonalizada", "[DuracaoPersonalizadaMinutos] IS NULL OR [DuracaoPersonalizadaMinutos] > 0");
                    table.CheckConstraint("CK_ProfissionalServico_PrecoPersonalizado", "[PrecoPersonalizado] IS NULL OR [PrecoPersonalizado] >= 0");
                    table.ForeignKey(
                        name: "FK_ProfissionalServico_Profissional_EmpresaId_ProfissionalId",
                        columns: x => new { x.EmpresaId, x.ProfissionalId },
                        principalTable: "Profissional",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProfissionalServico_Servico_EmpresaId_ServicoId",
                        columns: x => new { x.EmpresaId, x.ServicoId },
                        principalTable: "Servico",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConfiguracaoAgendamento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AntecedenciaMinimaHoras = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    AntecedenciaMaximaDias = table.Column<int>(type: "int", nullable: false, defaultValue: 90),
                    IntervaloEntreAtendimentosMinutos = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    PermiteAgendamentoMesmoDia = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    PrazoCancelamentoHoras = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    PermiteReagendamento = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    PrazoReagendamentoHoras = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ConfirmacaoAutomatica = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracaoAgendamento", x => x.Id);
                    table.CheckConstraint("CK_ConfiguracaoAgendamento_AntecedenciaMaxima", "[AntecedenciaMaximaDias] > 0");
                    table.CheckConstraint("CK_ConfiguracaoAgendamento_AntecedenciaMinima", "[AntecedenciaMinimaHoras] >= 0");
                    table.CheckConstraint("CK_ConfiguracaoAgendamento_Intervalo", "[IntervaloEntreAtendimentosMinutos] >= 0");
                    table.CheckConstraint("CK_ConfiguracaoAgendamento_PrazoCancelamento", "[PrazoCancelamentoHoras] >= 0");
                    table.CheckConstraint("CK_ConfiguracaoAgendamento_PrazoReagendamento", "[PrazoReagendamentoHoras] >= 0");
                    table.ForeignKey(
                        name: "FK_ConfiguracaoAgendamento_Unidade_UnidadeId",
                        column: x => x.UnidadeId,
                        principalTable: "Unidade",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContaFinanceira",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContaFinanceira", x => x.Id);
                    table.UniqueConstraint("AK_ContaFinanceira_Empresa_Unidade_Id", x => new { x.EmpresaId, x.UnidadeId, x.Id });
                    table.UniqueConstraint("AK_ContaFinanceira_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.ForeignKey(
                        name: "FK_ContaFinanceira_Unidade_EmpresaId_UnidadeId",
                        columns: x => new { x.EmpresaId, x.UnidadeId },
                        principalTable: "Unidade",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DespesaRecorrente",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoriaFinanceiraId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Periodicidade = table.Column<byte>(type: "tinyint", nullable: false),
                    DataInicio = table.Column<DateTime>(type: "date", nullable: false),
                    DataFim = table.Column<DateTime>(type: "date", nullable: true),
                    ProximaDataGeracao = table.Column<DateTime>(type: "date", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Observacoes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DespesaRecorrente", x => x.Id);
                    table.UniqueConstraint("AK_DespesaRecorrente_Empresa_Unidade_Id", x => new { x.EmpresaId, x.UnidadeId, x.Id });
                    table.UniqueConstraint("AK_DespesaRecorrente_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.ForeignKey(
                        name: "FK_DespesaRecorrente_CategoriaFinanceira_EmpresaId_CategoriaFinanceiraId",
                        columns: x => new { x.EmpresaId, x.CategoriaFinanceiraId },
                        principalTable: "CategoriaFinanceira",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DespesaRecorrente_Unidade_EmpresaId_UnidadeId",
                        columns: x => new { x.EmpresaId, x.UnidadeId },
                        principalTable: "Unidade",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExcecaoFuncionamento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataInicio = table.Column<DateOnly>(type: "date", nullable: false),
                    DataFim = table.Column<DateOnly>(type: "date", nullable: false),
                    Tipo = table.Column<byte>(type: "tinyint", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExcecaoFuncionamento", x => x.Id);
                    table.CheckConstraint("CK_ExcecaoFuncionamento_Data", "[DataFim] >= [DataInicio]");
                    table.CheckConstraint("CK_ExcecaoFuncionamento_Tipo", "[Tipo] IN (1, 2)");
                    table.ForeignKey(
                        name: "FK_ExcecaoFuncionamento_Unidade_UnidadeId",
                        column: x => x.UnidadeId,
                        principalTable: "Unidade",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HorarioFuncionamento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DiaSemana = table.Column<byte>(type: "tinyint", nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "time(0)", nullable: false),
                    HoraFim = table.Column<TimeOnly>(type: "time(0)", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorarioFuncionamento", x => x.Id);
                    table.CheckConstraint("CK_HorarioFuncionamento_DiaSemana", "[DiaSemana] BETWEEN 0 AND 6");
                    table.CheckConstraint("CK_HorarioFuncionamento_Horario", "[HoraFim] > [HoraInicio]");
                    table.ForeignKey(
                        name: "FK_HorarioFuncionamento_Unidade_UnidadeId",
                        column: x => x.UnidadeId,
                        principalTable: "Unidade",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProfissionalUnidade",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfissionalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfissionalUnidade", x => x.Id);
                    table.UniqueConstraint("AK_ProfissionalUnidade_Empresa_Unidade_Id", x => new { x.EmpresaId, x.UnidadeId, x.Id });
                    table.UniqueConstraint("AK_ProfissionalUnidade_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.ForeignKey(
                        name: "FK_ProfissionalUnidade_Profissional_EmpresaId_ProfissionalId",
                        columns: x => new { x.EmpresaId, x.ProfissionalId },
                        principalTable: "Profissional",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProfissionalUnidade_Unidade_EmpresaId_UnidadeId",
                        columns: x => new { x.EmpresaId, x.UnidadeId },
                        principalTable: "Unidade",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsuarioPerfil",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsuarioEmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PerfilId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataVinculo = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioPerfil", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsuarioPerfil_Perfil_EmpresaId_PerfilId",
                        columns: x => new { x.EmpresaId, x.PerfilId },
                        principalTable: "Perfil",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsuarioPerfil_UsuarioEmpresa_EmpresaId_UsuarioEmpresaId",
                        columns: x => new { x.EmpresaId, x.UsuarioEmpresaId },
                        principalTable: "UsuarioEmpresa",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsuarioUnidade",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsuarioEmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioUnidade", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsuarioUnidade_Unidade_EmpresaId_UnidadeId",
                        columns: x => new { x.EmpresaId, x.UnidadeId },
                        principalTable: "Unidade",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsuarioUnidade_UsuarioEmpresa_EmpresaId_UsuarioEmpresaId",
                        columns: x => new { x.EmpresaId, x.UsuarioEmpresaId },
                        principalTable: "UsuarioEmpresa",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SessaoCaixa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContaFinanceiraId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)1),
                    ValorAbertura = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorFechamento = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ValorEsperado = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DataAbertura = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    DataFechamento = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    ObservacoesAbertura = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ObservacoesFechamento = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessaoCaixa", x => x.Id);
                    table.UniqueConstraint("AK_SessaoCaixa_Empresa_Unidade_Conta_Id", x => new { x.EmpresaId, x.UnidadeId, x.ContaFinanceiraId, x.Id });
                    table.UniqueConstraint("AK_SessaoCaixa_Empresa_Unidade_Id", x => new { x.EmpresaId, x.UnidadeId, x.Id });
                    table.UniqueConstraint("AK_SessaoCaixa_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.ForeignKey(
                        name: "FK_SessaoCaixa_ContaFinanceira_EmpresaId_UnidadeId_ContaFinanceiraId",
                        columns: x => new { x.EmpresaId, x.UnidadeId, x.ContaFinanceiraId },
                        principalTable: "ContaFinanceira",
                        principalColumns: new[] { "EmpresaId", "UnidadeId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SessaoCaixa_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SessaoCaixa_Unidade_EmpresaId_UnidadeId",
                        columns: x => new { x.EmpresaId, x.UnidadeId },
                        principalTable: "Unidade",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PeriodoFuncionamentoExcepcional",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExcecaoFuncionamentoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "time(0)", nullable: false),
                    HoraFim = table.Column<TimeOnly>(type: "time(0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PeriodoFuncionamentoExcepcional", x => x.Id);
                    table.CheckConstraint("CK_PeriodoFuncionamentoExcepcional_Horario", "[HoraFim] > [HoraInicio]");
                    table.ForeignKey(
                        name: "FK_PeriodoFuncionamentoExcepcional_ExcecaoFuncionamento_ExcecaoFuncionamentoId",
                        column: x => x.ExcecaoFuncionamentoId,
                        principalTable: "ExcecaoFuncionamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Agendamento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfissionalUnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataHoraInicioUtc = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    DataHoraFimUtc = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    FusoHorario = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)1),
                    Observacoes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agendamento", x => x.Id);
                    table.UniqueConstraint("AK_Agendamento_Empresa_Unidade_Id", x => new { x.EmpresaId, x.UnidadeId, x.Id });
                    table.UniqueConstraint("AK_Agendamento_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.CheckConstraint("CK_Agendamento_Periodo", "[DataHoraFimUtc] > [DataHoraInicioUtc]");
                    table.CheckConstraint("CK_Agendamento_Status", "[Status] BETWEEN 1 AND 6");
                    table.ForeignKey(
                        name: "FK_Agendamento_Cliente_EmpresaId_ClienteId",
                        columns: x => new { x.EmpresaId, x.ClienteId },
                        principalTable: "Cliente",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Agendamento_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Agendamento_ProfissionalUnidade_EmpresaId_UnidadeId_ProfissionalUnidadeId",
                        columns: x => new { x.EmpresaId, x.UnidadeId, x.ProfissionalUnidadeId },
                        principalTable: "ProfissionalUnidade",
                        principalColumns: new[] { "EmpresaId", "UnidadeId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Agendamento_Unidade_EmpresaId_UnidadeId",
                        columns: x => new { x.EmpresaId, x.UnidadeId },
                        principalTable: "Unidade",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BloqueioProfissional",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfissionalUnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataHoraInicio = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    DataHoraFim = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BloqueioProfissional", x => x.Id);
                    table.CheckConstraint("CK_BloqueioProfissional_Periodo", "[DataHoraFim] > [DataHoraInicio]");
                    table.ForeignKey(
                        name: "FK_BloqueioProfissional_ProfissionalUnidade_EmpresaId_ProfissionalUnidadeId",
                        columns: x => new { x.EmpresaId, x.ProfissionalUnidadeId },
                        principalTable: "ProfissionalUnidade",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DisponibilidadeProfissional",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfissionalUnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DiaSemana = table.Column<byte>(type: "tinyint", nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "time(0)", nullable: false),
                    HoraFim = table.Column<TimeOnly>(type: "time(0)", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DisponibilidadeProfissional", x => x.Id);
                    table.CheckConstraint("CK_DisponibilidadeProfissional_DiaSemana", "[DiaSemana] BETWEEN 0 AND 6");
                    table.CheckConstraint("CK_DisponibilidadeProfissional_Horario", "[HoraFim] > [HoraInicio]");
                    table.ForeignKey(
                        name: "FK_DisponibilidadeProfissional_ProfissionalUnidade_EmpresaId_ProfissionalUnidadeId",
                        columns: x => new { x.EmpresaId, x.ProfissionalUnidadeId },
                        principalTable: "ProfissionalUnidade",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemAgendamento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AgendamentoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServicoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomeServico = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PrecoAplicado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DuracaoAplicadaMinutos = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemAgendamento", x => x.Id);
                    table.UniqueConstraint("AK_ItemAgendamento_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.CheckConstraint("CK_ItemAgendamento_DuracaoAplicada", "[DuracaoAplicadaMinutos] > 0");
                    table.CheckConstraint("CK_ItemAgendamento_PrecoAplicado", "[PrecoAplicado] >= 0");
                    table.ForeignKey(
                        name: "FK_ItemAgendamento_Agendamento_EmpresaId_AgendamentoId",
                        columns: x => new { x.EmpresaId, x.AgendamentoId },
                        principalTable: "Agendamento",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemAgendamento_Servico_EmpresaId_ServicoId",
                        columns: x => new { x.EmpresaId, x.ServicoId },
                        principalTable: "Servico",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LancamentoFinanceiro",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoriaFinanceiraId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AgendamentoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DespesaRecorrenteId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Tipo = table.Column<byte>(type: "tinyint", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)1),
                    Descricao = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DataCompetencia = table.Column<DateTime>(type: "date", nullable: false),
                    DataVencimento = table.Column<DateTime>(type: "date", nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LancamentoFinanceiro", x => x.Id);
                    table.UniqueConstraint("AK_LancamentoFinanceiro_Empresa_Unidade_Id", x => new { x.EmpresaId, x.UnidadeId, x.Id });
                    table.UniqueConstraint("AK_LancamentoFinanceiro_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.ForeignKey(
                        name: "FK_LancamentoFinanceiro_Agendamento_EmpresaId_UnidadeId_AgendamentoId",
                        columns: x => new { x.EmpresaId, x.UnidadeId, x.AgendamentoId },
                        principalTable: "Agendamento",
                        principalColumns: new[] { "EmpresaId", "UnidadeId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LancamentoFinanceiro_CategoriaFinanceira_EmpresaId_CategoriaFinanceiraId",
                        columns: x => new { x.EmpresaId, x.CategoriaFinanceiraId },
                        principalTable: "CategoriaFinanceira",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LancamentoFinanceiro_DespesaRecorrente_EmpresaId_UnidadeId_DespesaRecorrenteId",
                        columns: x => new { x.EmpresaId, x.UnidadeId, x.DespesaRecorrenteId },
                        principalTable: "DespesaRecorrente",
                        principalColumns: new[] { "EmpresaId", "UnidadeId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LancamentoFinanceiro_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LancamentoFinanceiro_Unidade_EmpresaId_UnidadeId",
                        columns: x => new { x.EmpresaId, x.UnidadeId },
                        principalTable: "Unidade",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovimentacaoFinanceira",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmpresaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LancamentoFinanceiroId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContaFinanceiraId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessaoCaixaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FormaPagamento = table.Column<byte>(type: "tinyint", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DataMovimentacao = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimentacaoFinanceira", x => x.Id);
                    table.UniqueConstraint("AK_MovimentacaoFinanceira_EmpresaId_Id", x => new { x.EmpresaId, x.Id });
                    table.ForeignKey(
                        name: "FK_MovimentacaoFinanceira_ContaFinanceira_EmpresaId_UnidadeId_ContaFinanceiraId",
                        columns: x => new { x.EmpresaId, x.UnidadeId, x.ContaFinanceiraId },
                        principalTable: "ContaFinanceira",
                        principalColumns: new[] { "EmpresaId", "UnidadeId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimentacaoFinanceira_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimentacaoFinanceira_LancamentoFinanceiro_EmpresaId_UnidadeId_LancamentoFinanceiroId",
                        columns: x => new { x.EmpresaId, x.UnidadeId, x.LancamentoFinanceiroId },
                        principalTable: "LancamentoFinanceiro",
                        principalColumns: new[] { "EmpresaId", "UnidadeId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimentacaoFinanceira_SessaoCaixa_EmpresaId_UnidadeId_ContaFinanceiraId_SessaoCaixaId",
                        columns: x => new { x.EmpresaId, x.UnidadeId, x.ContaFinanceiraId, x.SessaoCaixaId },
                        principalTable: "SessaoCaixa",
                        principalColumns: new[] { "EmpresaId", "UnidadeId", "ContaFinanceiraId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimentacaoFinanceira_Unidade_EmpresaId_UnidadeId",
                        columns: x => new { x.EmpresaId, x.UnidadeId },
                        principalTable: "Unidade",
                        principalColumns: new[] { "EmpresaId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Agendamento_Empresa_Cliente_Inicio",
                table: "Agendamento",
                columns: new[] { "EmpresaId", "ClienteId", "DataHoraInicioUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Agendamento_Empresa_ProfissionalUnidade_Inicio",
                table: "Agendamento",
                columns: new[] { "EmpresaId", "ProfissionalUnidadeId", "DataHoraInicioUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Agendamento_Empresa_Unidade_Inicio",
                table: "Agendamento",
                columns: new[] { "EmpresaId", "UnidadeId", "DataHoraInicioUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Agendamento_EmpresaId_UnidadeId_ProfissionalUnidadeId",
                table: "Agendamento",
                columns: new[] { "EmpresaId", "UnidadeId", "ProfissionalUnidadeId" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditoriaEmpresa_Empresa_DataAlteracao",
                table: "AuditoriaEmpresa",
                columns: new[] { "EmpresaId", "DataAlteracao" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditoriaEmpresa_UsuarioId",
                table: "AuditoriaEmpresa",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_BloqueioProfissional_Empresa_Vinculo_Inicio_Ativo",
                table: "BloqueioProfissional",
                columns: new[] { "EmpresaId", "ProfissionalUnidadeId", "DataHoraInicio", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "IX_CategoriaFinanceira_Empresa_Ativo",
                table: "CategoriaFinanceira",
                columns: new[] { "EmpresaId", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "UX_CategoriaFinanceira_Empresa_Tipo_Nome",
                table: "CategoriaFinanceira",
                columns: new[] { "EmpresaId", "Tipo", "Nome" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_Empresa_Nome",
                table: "Cliente",
                columns: new[] { "EmpresaId", "Nome" });

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_EmpresaId",
                table: "Cliente",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "UX_Cliente_Empresa_Documento",
                table: "Cliente",
                columns: new[] { "EmpresaId", "Documento" },
                unique: true,
                filter: "[Documento] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_ConfiguracaoAgendamento_UnidadeId",
                table: "ConfiguracaoAgendamento",
                column: "UnidadeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContaFinanceira_Empresa_Unidade_Ativo",
                table: "ContaFinanceira",
                columns: new[] { "EmpresaId", "UnidadeId", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "UX_ContaFinanceira_Empresa_Unidade_Nome",
                table: "ContaFinanceira",
                columns: new[] { "EmpresaId", "UnidadeId", "Nome" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DespesaRecorrente_Categoria",
                table: "DespesaRecorrente",
                columns: new[] { "EmpresaId", "CategoriaFinanceiraId" });

            migrationBuilder.CreateIndex(
                name: "IX_DespesaRecorrente_Unidade_ProximaGeracao",
                table: "DespesaRecorrente",
                columns: new[] { "EmpresaId", "UnidadeId", "Ativo", "ProximaDataGeracao" });

            migrationBuilder.CreateIndex(
                name: "IX_DisponibilidadeProfissional_Empresa_Vinculo_Dia_Ativo",
                table: "DisponibilidadeProfissional",
                columns: new[] { "EmpresaId", "ProfissionalUnidadeId", "DiaSemana", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "IX_Empresa_Ativa",
                table: "Empresa",
                column: "Ativa");

            migrationBuilder.CreateIndex(
                name: "UX_Empresa_Cnpj",
                table: "Empresa",
                column: "Cnpj",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExcecaoFuncionamento_Unidade_Data",
                table: "ExcecaoFuncionamento",
                columns: new[] { "UnidadeId", "DataInicio", "DataFim" });

            migrationBuilder.CreateIndex(
                name: "IX_HorarioFuncionamento_Unidade_Dia_Ativo",
                table: "HorarioFuncionamento",
                columns: new[] { "UnidadeId", "DiaSemana", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "IX_ItemAgendamento_Empresa_Agendamento",
                table: "ItemAgendamento",
                columns: new[] { "EmpresaId", "AgendamentoId" });

            migrationBuilder.CreateIndex(
                name: "IX_ItemAgendamento_Empresa_Servico",
                table: "ItemAgendamento",
                columns: new[] { "EmpresaId", "ServicoId" });

            migrationBuilder.CreateIndex(
                name: "IX_LancamentoFinanceiro_Categoria_Competencia",
                table: "LancamentoFinanceiro",
                columns: new[] { "EmpresaId", "CategoriaFinanceiraId", "DataCompetencia" });

            migrationBuilder.CreateIndex(
                name: "IX_LancamentoFinanceiro_Unidade_Status_Vencimento",
                table: "LancamentoFinanceiro",
                columns: new[] { "EmpresaId", "UnidadeId", "Status", "DataVencimento" });

            migrationBuilder.CreateIndex(
                name: "UX_LancamentoFinanceiro_DespesaRecorrente_Competencia",
                table: "LancamentoFinanceiro",
                columns: new[] { "EmpresaId", "UnidadeId", "DespesaRecorrenteId", "DataCompetencia" },
                unique: true,
                filter: "[DespesaRecorrenteId] IS NOT NULL AND [Tipo] = 2");

            migrationBuilder.CreateIndex(
                name: "UX_LancamentoFinanceiro_Empresa_Unidade_Agendamento_Receita",
                table: "LancamentoFinanceiro",
                columns: new[] { "EmpresaId", "UnidadeId", "AgendamentoId" },
                unique: true,
                filter: "[AgendamentoId] IS NOT NULL AND [Tipo] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_MovimentacaoFinanceira_Conta_Data",
                table: "MovimentacaoFinanceira",
                columns: new[] { "EmpresaId", "ContaFinanceiraId", "DataMovimentacao" });

            migrationBuilder.CreateIndex(
                name: "IX_MovimentacaoFinanceira_Empresa_Unidade_Lancamento",
                table: "MovimentacaoFinanceira",
                columns: new[] { "EmpresaId", "UnidadeId", "LancamentoFinanceiroId" });

            migrationBuilder.CreateIndex(
                name: "IX_MovimentacaoFinanceira_EmpresaId_UnidadeId_ContaFinanceiraId_SessaoCaixaId",
                table: "MovimentacaoFinanceira",
                columns: new[] { "EmpresaId", "UnidadeId", "ContaFinanceiraId", "SessaoCaixaId" });

            migrationBuilder.CreateIndex(
                name: "IX_MovimentacaoFinanceira_Unidade_Data",
                table: "MovimentacaoFinanceira",
                columns: new[] { "EmpresaId", "UnidadeId", "DataMovimentacao" });

            migrationBuilder.CreateIndex(
                name: "IX_Perfil_Empresa_Ativo",
                table: "Perfil",
                columns: new[] { "EmpresaId", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "UX_Perfil_Empresa_Codigo",
                table: "Perfil",
                columns: new[] { "EmpresaId", "Codigo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Perfil_Empresa_Nome",
                table: "Perfil",
                columns: new[] { "EmpresaId", "Nome" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Perfil_Empresa_PerfilPadrao",
                table: "Perfil",
                column: "EmpresaId",
                unique: true,
                filter: "[PerfilPadrao] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_PerfilPermissao_Permissao_Ativo",
                table: "PerfilPermissao",
                columns: new[] { "PermissaoId", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "UX_PerfilPermissao_Empresa_Perfil_Permissao",
                table: "PerfilPermissao",
                columns: new[] { "EmpresaId", "PerfilId", "PermissaoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PeriodoFuncionamentoExcepcional_ExcecaoId",
                table: "PeriodoFuncionamentoExcepcional",
                column: "ExcecaoFuncionamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Permissao_Modulo_Ativo",
                table: "Permissao",
                columns: new[] { "Modulo", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "UX_Permissao_Codigo",
                table: "Permissao",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Profissional_Empresa_Nome",
                table: "Profissional",
                columns: new[] { "EmpresaId", "Nome" });

            migrationBuilder.CreateIndex(
                name: "IX_Profissional_EmpresaId",
                table: "Profissional",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfissionalServico_Empresa_Servico_Ativo",
                table: "ProfissionalServico",
                columns: new[] { "EmpresaId", "ServicoId", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "UX_ProfissionalServico_Empresa_Profissional_Servico",
                table: "ProfissionalServico",
                columns: new[] { "EmpresaId", "ProfissionalId", "ServicoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProfissionalUnidade_Empresa_Unidade_Ativo",
                table: "ProfissionalUnidade",
                columns: new[] { "EmpresaId", "UnidadeId", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "UX_ProfissionalUnidade_Empresa_Profissional_Unidade",
                table: "ProfissionalUnidade",
                columns: new[] { "EmpresaId", "ProfissionalId", "UnidadeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProfissionalUsuario_UsuarioId",
                table: "ProfissionalUsuario",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "UX_ProfissionalUsuario_Empresa_Profissional",
                table: "ProfissionalUsuario",
                columns: new[] { "EmpresaId", "ProfissionalId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_ProfissionalUsuario_Empresa_Usuario",
                table: "ProfissionalUsuario",
                columns: new[] { "EmpresaId", "UsuarioId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Servico_Empresa_Nome",
                table: "Servico",
                columns: new[] { "EmpresaId", "Nome" });

            migrationBuilder.CreateIndex(
                name: "IX_Servico_EmpresaId",
                table: "Servico",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_SessaoCaixa_Unidade_DataAbertura",
                table: "SessaoCaixa",
                columns: new[] { "EmpresaId", "UnidadeId", "DataAbertura" });

            migrationBuilder.CreateIndex(
                name: "UX_SessaoCaixa_Conta_SessaoAberta",
                table: "SessaoCaixa",
                columns: new[] { "EmpresaId", "UnidadeId", "ContaFinanceiraId" },
                unique: true,
                filter: "[Status] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Unidade_EmpresaId",
                table: "Unidade",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Unidade_EmpresaId_Ativa",
                table: "Unidade",
                columns: new[] { "EmpresaId", "Ativa" });

            migrationBuilder.CreateIndex(
                name: "UX_Unidade_Cnpj",
                table: "Unidade",
                column: "Cnpj",
                unique: true,
                filter: "[Cnpj] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "Usuario",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Usuario_NormalizedEmail",
                table: "Usuario",
                column: "NormalizedEmail",
                unique: true,
                filter: "[NormalizedEmail] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioEmpresa_Empresa_Ativo",
                table: "UsuarioEmpresa",
                columns: new[] { "EmpresaId", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "UX_UsuarioEmpresa_Usuario_Empresa",
                table: "UsuarioEmpresa",
                columns: new[] { "UsuarioId", "EmpresaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioPerfil_Empresa_Perfil_Ativo",
                table: "UsuarioPerfil",
                columns: new[] { "EmpresaId", "PerfilId", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "UX_UsuarioPerfil_Empresa_Usuario_Perfil",
                table: "UsuarioPerfil",
                columns: new[] { "EmpresaId", "UsuarioEmpresaId", "PerfilId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioUnidade_Empresa_Unidade_Ativo",
                table: "UsuarioUnidade",
                columns: new[] { "EmpresaId", "UnidadeId", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "UX_UsuarioUnidade_Empresa_UsuarioEmpresa_Unidade",
                table: "UsuarioUnidade",
                columns: new[] { "EmpresaId", "UsuarioEmpresaId", "UnidadeId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AuditoriaEmpresa");

            migrationBuilder.DropTable(
                name: "BloqueioProfissional");

            migrationBuilder.DropTable(
                name: "ConfiguracaoAgendamento");

            migrationBuilder.DropTable(
                name: "DisponibilidadeProfissional");

            migrationBuilder.DropTable(
                name: "HorarioFuncionamento");

            migrationBuilder.DropTable(
                name: "ItemAgendamento");

            migrationBuilder.DropTable(
                name: "MovimentacaoFinanceira");

            migrationBuilder.DropTable(
                name: "PerfilPermissao");

            migrationBuilder.DropTable(
                name: "PeriodoFuncionamentoExcepcional");

            migrationBuilder.DropTable(
                name: "ProfissionalServico");

            migrationBuilder.DropTable(
                name: "ProfissionalUsuario");

            migrationBuilder.DropTable(
                name: "UsuarioPerfil");

            migrationBuilder.DropTable(
                name: "UsuarioUnidade");

            migrationBuilder.DropTable(
                name: "LancamentoFinanceiro");

            migrationBuilder.DropTable(
                name: "SessaoCaixa");

            migrationBuilder.DropTable(
                name: "Permissao");

            migrationBuilder.DropTable(
                name: "ExcecaoFuncionamento");

            migrationBuilder.DropTable(
                name: "Servico");

            migrationBuilder.DropTable(
                name: "Perfil");

            migrationBuilder.DropTable(
                name: "UsuarioEmpresa");

            migrationBuilder.DropTable(
                name: "Agendamento");

            migrationBuilder.DropTable(
                name: "DespesaRecorrente");

            migrationBuilder.DropTable(
                name: "ContaFinanceira");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "Cliente");

            migrationBuilder.DropTable(
                name: "ProfissionalUnidade");

            migrationBuilder.DropTable(
                name: "CategoriaFinanceira");

            migrationBuilder.DropTable(
                name: "Profissional");

            migrationBuilder.DropTable(
                name: "Unidade");

            migrationBuilder.DropTable(
                name: "Empresa");
        }
    }
}
