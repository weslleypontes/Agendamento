
using System.Text;

using Agendamento.Infrastructure.Configurations;
using Agendamento.Infrastructure.Data;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using Agendamento.Application.Interfaces.Seguranca;
using Agendamento.Infrastructure.Services.Seguranca;

using Agendamento.Application.Interfaces.Empresas;
using Agendamento.Application.Validators.Empresas;
using Agendamento.Infrastructure.Services.Empresas;

using Agendamento.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

using Agendamento.Application.Interfaces.Autenticacao;
using Agendamento.Infrastructure.Services.Autenticacao;

using Agendamento.API.Authorization;
using Microsoft.AspNetCore.Authorization;

using Microsoft.OpenApi;

using Agendamento.Application.Interfaces.Usuarios;
using Agendamento.Application.Validators.Usuarios;
using Agendamento.Infrastructure.Services.Usuarios;

using Agendamento.Application.Interfaces.Clientes;
using Agendamento.Application.Validators.Clientes;
using Agendamento.Infrastructure.Services.Clientes;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// OpenAPI
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Agendamento API",
        Version = "v1",
        Description = "API do sistema SaaS de agendamento."
    });

    // Configuração JWT Bearer
    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Informe o token JWT."
        });

    // Exigência de autenticação
    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });

    options.OperationFilter<Agendamento.API.Swagger.SwaggerAuthorizeOperationFilter>();
});

// Banco de dados
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "A connection string DefaultConnection não foi configurada.");
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// ASP.NET Core Identity
builder.Services
    .AddIdentityCore<UsuarioIdentity>(options =>
    {
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;

        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(15);

        options.SignIn.RequireConfirmedEmail = false;
    })
    .AddEntityFrameworkStores<AppDbContext>();

// Configuração JWT
builder.Services
    .AddOptions<JwtConfiguration>()
    .Bind(builder.Configuration.GetSection(JwtConfiguration.SectionName))
    .ValidateOnStart();

builder.Services.AddSingleton(sp =>
{
    var configuration = sp
        .GetRequiredService<IOptions<JwtConfiguration>>()
        .Value;

    configuration.Validar();

    return configuration;
});

// Autenticação JWT
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtConfiguration = builder.Configuration
            .GetSection(JwtConfiguration.SectionName)
            .Get<JwtConfiguration>()
            ?? throw new InvalidOperationException(
                "A configuração JWT não foi encontrada.");

        jwtConfiguration.Validar();

        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtConfiguration.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtConfiguration.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtConfiguration.SecretKey)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

// Autorização
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

builder.Services.AddSingleton<
    IAuthorizationPolicyProvider,
    PermissaoPolicyProvider>();

builder.Services.AddScoped<
    IAuthorizationHandler,
    PermissaoAuthorizationHandler>();

// Serviços de segurança
builder.Services.AddScoped<IPermissaoService, PermissaoService>();

builder.Services.AddScoped<
    ISegurancaInicializacaoService,
    SegurancaInicializacaoService>();

// Serviços de empresas
builder.Services.AddScoped<CriarEmpresaValidator>();

builder.Services.AddScoped<
    IEmpresaService,
    EmpresaService>();
// Serviços de usuários
builder.Services.AddScoped<CriarUsuarioValidator>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAutenticacaoService, AutenticacaoService>();
builder.Services.AddScoped<AtualizarUsuarioValidator>();

// Serviços de clientes
builder.Services.AddScoped<CriarClienteValidator>();
builder.Services.AddScoped<AtualizarClienteValidator>();
builder.Services.AddScoped<IClienteService, ClienteService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Agendamento API v1");

        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

// A autenticação deve vir antes da autorização.
app.UseAuthentication();
app.UseAuthorization();

// Inicialização do catálogo de segurança.
await using (var scope = app.Services.CreateAsyncScope())
{
    var segurancaInicializacao = scope.ServiceProvider
        .GetRequiredService<ISegurancaInicializacaoService>();

    await segurancaInicializacao.InicializarAsync();
}

app.MapControllers();

app.Run();
